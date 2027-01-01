<#
.SYNOPSIS
    Draws the animated winter calendar shown in the root README.
.DESCRIPTION
    Writes an SVG of a winter landscape in text art, two lines per day. A railway winds through
    it: the train drives to the right, disappears into a tunnel, comes out one level lower
    driving to the left, and so on. GitHub shows SVG animations in a README; JavaScript would
    not run there. Change the art below and run the script again to update the picture.
.EXAMPLE
    ./powershell/make-calendar.ps1
#>
param([string] $OutFile = (Join-Path (Split-Path $PSScriptRoot -Parent) 'docs/calendar.svg'))

# A calm winter palette: ice blue and white, muted blue-grey for the rest, and a soft warm
# color only for the stars and the lit windows.
$colors = @{
    text = '#d6eaf8'; frost = '#6f8ea6'; ice = '#a9dcff'; deep = '#6fb0dd'; white = '#ffffff'
    pine = '#86c5b4'; warm = '#ffd27a'; rose = '#e8a0a0'
}
# The train hides the scenery behind it with boxes in this color, so it must be a flat color.
$background = '#10283e'

# The landscape, two lines per day. Each piece is "color=text", separated by ¦.
# The rail lines are left empty: the script draws the rails and the tunnel entrances.
$art = @(
    # Day 1: Dusty Shed
    "frost=  .   '   ¦white=_/\_¦frost=     .     '    .    ¦ice=()¦frost=   ."
    "frost= ~dust~  ¦white=|_¦warm=[]¦white=_|¦frost=   ¦pine=/\  /\¦frost=   ¦ice=[07][12][07]"
    # Day 2: Fulminating Farmland
    "pine= ,,,,, ¦white=o¦frost=- - -¦rose=o¦frost=- - -¦ice=o¦frost=- - -¦warm=o¦pine= ,,,,, ,,,,,"
    "frost=  ¦pine=,,,, ¦white=[@]>¦frost=  .  '  ¦pine=,,,,,,  ,,,,,"
    # Day 3: Foggy Forest
    "frost=  ¦pine= /\  /\ ¦frost=~ ~ fog ~ ~¦pine= /\  /\  /\ ¦frost= ~ ~"
    ""
    # Day 4: Perilous Pier
    "frost=   .     ¦white=_____¦frost=    .      ¦text=|| | ||| | || |¦frost=   ."
    "deep= ~ ~ ~ ~ ¦white=| | |¦deep= ~  ~ ~ ~  ~ ~  ~ ~ ~  ~ "
    # Day 5: Rhythmic Factory
    "frost=   ¦white=_||_¦frost=  o  O    .        ¦text=[1][2][3]¦frost=    ."
    "frost=  ¦white=|__|¦warm=[]¦white=__|¦frost=  ~ . . . ~  ¦text=[4][5][6]"
    # Day 6: Obscured Airfield
    "frost=  ¦warm=o ¦frost=. ¦warm=o ¦frost=. ¦warm=o ¦frost=. ¦warm=o¦frost=    ¦white=-=(o)=-¦frost=   ~ ~ ~"
    ""
    # Day 7: Lava Flows
    "frost=     ¦white=__/¦rose=^^¦white=\__¦frost=       .          ¦rose=x¦frost=    ."
    "frost=   ¦white=/¦rose= ~~ lava ~~ ¦white=\¦frost=  - -- - ¦rose=-->¦frost= ¦rose=X"
    # Day 8: Word Pass
    "white=   /\      /\/\     ¦frost=h g t d c w¦white=    /\"
    "frost=  ¦white=/  \  /\/    \  ¦frost= s c v s t d  ¦white=/  \"
    # Day 9: Peaceful Parlor
    "frost=  ¦ice=F--7  ¦white=(@)¦ice=  L-7  F---J  ¦white=(@)¦ice=  L--7"
    ""
    # Day 10: Icy Expanse
    "deep= ~ ~ ¦white=@ . . . ¦ice=S¦deep= ~ ~ ~ ¦white=@ . . ¦ice=S¦deep= ~ ~ ~   ~ ~ "
    "deep=  ~ ~ ~   ~ ~ ¦white=#.#.#¦deep= ~ ~ ~ ¦white=@¦deep= ~ ~ ~ ~   ~ ~ "
    # Day 11: Sprawling Warehouse
    "frost=   ¦white=____________¦frost=    .      ¦text=acc = 2026¦frost=   ."
    "frost=  ¦white=|[#][#][#][#]|¦frost=           ¦text=jmp +1  nop"
    # Day 12: Unfathomable Workshop
    "frost=  ¦white=/\__/\¦warm=[]¦white=__¦frost=   ¦text=[ [ [ ¦warm=o¦text= ] ] ]¦frost=  19^10 rooms"
    ""
)
$artWidth = 46
$railRows = @(5, 11, 17, 23)   # the train drives right on the first, left on the second, ...
$portalWidth = 2               # tunnel entrances at both ends of every rail line

# The train: three wagons and a locomotive, three lines each, all drawn facing right.
# Going left, the same drawing is mirrored. The bottom line runs on the rails.
$carWidth = 12
$wagon = @(
    "ice= __________ "
    "ice= |¦warm=[]¦ice= ¦warm=[]¦ice= ¦warm=[]¦ice=| "
    "frost==¦ice=-¦text=(o)¦ice=--¦text=(o)¦ice=- "
)
$locomotive = @(
    "white=    ||____  "
    "white= ___||_¦warm=[]¦white=|\ "
    "frost==¦text=(o)(o)¦white=-¦text=(o)¦white=>"
)
$cars = @($locomotive, $wagon, $wagon, $wagon)   # front to back
$stepTime = 0.09                                 # seconds per character the train moves

# Sizes, in pixels.
$fontSize = 15; $lineHeight = 23; $charWidth = 9.2; $margin = 24

function ConvertTo-Xml([string] $text) { [Security.SecurityElement]::Escape($text) }
function Get-CharPositions([double] $start, [int] $count) {
    # One x per character puts every character on a fixed grid, whatever monospace font the
    # viewer has, so the train lines up with the rails and the tunnels.
    (0..($count - 1) | ForEach-Object { [math]::Round($start + $_ * $charWidth, 2) }) -join ' '
}
function New-Tspan([string] $text, [string] $color, [string] $extra = '') {
    "<tspan fill=""$($colors[$color])""$extra>$(ConvertTo-Xml $text)</tspan>"
}
function ConvertTo-TspanList([string] $line) {
    $pieces = foreach ($piece in $line -split '¦') {
        # Split at the first = only, because the art itself contains =.
        $color, $text = $piece -split '=', 2
        New-Tspan $text $color
    }
    $pieces -join ''
}

# Paint the landscape into a grid of characters and colors, then add rails and tunnels.
$rowCount = $art.Count
$chars = New-Object 'char[][]' $rowCount
$tints = New-Object 'string[][]' $rowCount
for ($row = 0; $row -lt $rowCount; $row++) {
    $chars[$row] = (' ' * $artWidth).ToCharArray()
    $tints[$row] = [string[]]::new($artWidth)
}
function Write-Cell([int] $row, [int] $column, [char] $char, [string] $color) {
    $chars[$row][$column] = $char
    $tints[$row][$column] = $color
}

for ($row = 0; $row -lt $rowCount; $row++) {
    if (-not $art[$row]) { continue }
    $column = 0
    foreach ($piece in $art[$row] -split '¦') {
        $color, $text = $piece -split '=', 2
        if ($column + $text.Length -gt $artWidth) { throw "Line $row of the art is wider than $artWidth characters." }
        foreach ($char in $text.ToCharArray()) { Write-Cell $row $column $char $color; $column++ }
    }
}

$leftTunnel = @('#\', '#|', '#|')
$rightTunnel = @('/#', '|#', '|#')
foreach ($rail in $railRows) {
    for ($column = $portalWidth; $column -lt $artWidth - $portalWidth; $column++) {
        if ($chars[$rail][$column] -eq ' ') { Write-Cell $rail $column '=' 'frost' }
    }
    for ($line = 0; $line -lt 3; $line++) {
        $row = $rail - 2 + $line
        for ($i = 0; $i -lt $portalWidth; $i++) {
            foreach ($tunnel in @(@{ Text = $leftTunnel[$line]; Column = 0 }, @{ Text = $rightTunnel[$line]; Column = $artWidth - $portalWidth })) {
                $char = $tunnel.Text[$i]
                Write-Cell $row ($tunnel.Column + $i) $char ($char -eq '#' ? 'white' : 'frost')
            }
        }
    }
}

function ConvertTo-GridTspans([int] $row) {
    # Join neighbouring characters of the same color into one tspan; spaces take any color.
    $result = ''; $run = ''; $runColor = 'text'
    for ($column = 0; $column -lt $artWidth; $column++) {
        $char = $chars[$row][$column]
        $color = $char -eq ' ' ? $runColor : $tints[$row][$column]
        if ($color -ne $runColor -and $run) { $result += New-Tspan $run $runColor; $run = '' }
        $runColor = $color
        $run += $char
    }
    $result + (New-Tspan $run $runColor)
}

# Lay out the picture.
$columns = $artWidth + 7
$width = [int]($columns * $charWidth + 2 * $margin)
$titleY = $margin + $lineHeight
$artTop = $titleY + 2 * $lineHeight          # baseline of the first line of art
$footerY = $artTop + ($rowCount + 1) * $lineHeight
$height = [int]($footerY + $margin)
$rowDelay = 0.35; $firstRow = 0.6

$lines = New-Object System.Collections.Generic.List[string]
function Add-Text([double] $y, [string] $content, [double] $delay, [int] $charCount = 0) {
    $x = $charCount -gt 0 ? (Get-CharPositions $margin $charCount) : $margin
    $lines.Add("<text x=""$x"" y=""$y"" class=""row"" style=""animation-delay:${delay}s"" xml:space=""preserve"">$content</text>")
}

Add-Text $titleY ("<tspan class=""glow"" fill=""$($colors.ice)"">❄</tspan>" + (New-Tspan '  Advent of Code 2026' 'white') + (New-Tspan '  in C#' 'frost')) 0.1

$dayCount = $rowCount / 2
for ($row = 0; $row -lt $rowCount; $row++) {
    $day = [math]::Floor($row / 2) + 1
    $appear = [math]::Round($firstRow + ($day - 1) * $rowDelay, 2)
    $content = ConvertTo-GridTspans $row
    $charCount = $artWidth
    if ($row % 2 -eq 1) {
        $starPop = [math]::Round($appear + 0.25, 2)
        $twinkle = [math]::Round($firstRow + $dayCount * $rowDelay + 0.6 + ($day % 5) * 0.7, 2)
        $label = "{0,4} " -f $day
        $content += (New-Tspan $label 'frost') + (New-Tspan '**' 'warm' " class=""star"" style=""animation-delay:${starPop}s,${twinkle}s""")
        $charCount += $label.Length + 2
    }
    Add-Text ($artTop + $row * $lineHeight) $content $appear $charCount
}

$footerDelay = [math]::Round($firstRow + $dayCount * $rowDelay + 0.3, 2)
Add-Text $footerY ((New-Tspan 'All ' 'text') + (New-Tspan '24' 'warm') + (New-Tspan ' stars collected' 'text')) $footerDelay

# The route of every car, one character per step: along a rail line from tunnel to tunnel,
# then one step inside the tunnel to jump to the next rail line.
$hiddenLeft = $portalWidth - $carWidth
$hiddenRight = $artWidth - $portalWidth
$stepsPerLine = $hiddenRight - $hiddenLeft
$totalSteps = $railRows.Count * ($stepsPerLine + 1)
$duration = [math]::Round($totalSteps * $stepTime, 2)

function Get-CarTransform([int] $column, [int] $rail, [int] $direction) {
    # Cars are drawn around their own center, so mirroring keeps them in place.
    $x = [math]::Round($margin + ($column + $carWidth / 2) * $charWidth, 2)
    $y = $artTop + ($rail - 2) * $lineHeight
    "translate(${x}px, ${y}px) scale($direction, 1)"
}
function Get-Percent([int] $step) { [math]::Round(100 * $step / $totalSteps, 4) }

$keyframes = New-Object System.Collections.Generic.List[string]
for ($index = 0; $index -lt $railRows.Count; $index++) {
    $rail = $railRows[$index]
    $goingRight = $index % 2 -eq 0
    $from = $goingRight ? $hiddenLeft : $hiddenRight
    $to = $goingRight ? $hiddenRight : $hiddenLeft
    $direction = $goingRight ? 1 : -1
    $start = $index * ($stepsPerLine + 1)
    $keyframes.Add("$(Get-Percent $start)% { transform: $(Get-CarTransform $from $rail $direction); animation-timing-function: steps($stepsPerLine, end); }")
    $keyframes.Add("$(Get-Percent ($start + $stepsPerLine))% { transform: $(Get-CarTransform $to $rail $direction); animation-timing-function: steps(1, end); }")
}
$keyframes.Add("100% { transform: $(Get-CarTransform $hiddenLeft $railRows[0] 1); }")

# Each car follows the same route, one car length behind the one in front.
$halfCar = $carWidth / 2 * $charWidth
$carLines = New-Object System.Collections.Generic.List[string]
for ($index = 0; $index -lt $cars.Count; $index++) {
    $delay = [math]::Round(-$duration + $index * $carWidth * $stepTime, 2)
    # Without animation, the train stands still on the first rail line.
    $still = Get-CarTransform (32 - $index * $carWidth) $railRows[0] 1
    $carLines.Add("<g class=""car"" style=""animation-delay:${delay}s; transform:$still"">")
    $carLines.Add("  <rect x=""-$halfCar"" y=""-$([math]::Round($lineHeight * 0.78, 2))"" width=""$($carWidth * $charWidth)"" height=""$(3 * $lineHeight)"" fill=""$background""/>")
    for ($line = 0; $line -lt 3; $line++) {
        $carLines.Add("  <text x=""$(Get-CharPositions (-$halfCar) $carWidth)"" y=""$($line * $lineHeight)"" xml:space=""preserve"">$(ConvertTo-TspanList $cars[$index][$line])</text>")
    }
    if ($index -eq 0) {
        foreach ($puff in @(@('o', 0), @('O', 0.9), @('o', 1.8))) {
            $carLines.Add("  <text x=""$(-1.5 * $charWidth)"" y=""-$lineHeight"" class=""smoke"" style=""animation-delay:$($puff[1])s"" fill=""$($colors.frost)"">$($puff[0])</text>")
        }
    }
    $carLines.Add("</g>")
}

$tunnelLeft = $margin + $portalWidth * $charWidth
$tunnelWidth = ($artWidth - 2 * $portalWidth) * $charWidth

$svg = @"
<svg xmlns="http://www.w3.org/2000/svg" width="$width" height="$height" viewBox="0 0 $width $height" role="img" aria-label="My winter calendar for Advent of Code 2026: all 12 days solved, 24 stars, with a train winding through the landscape">
  <defs>
    <clipPath id="card"><rect width="$width" height="$height" rx="12"/></clipPath>
    <clipPath id="tunnels"><rect x="$tunnelLeft" y="0" width="$tunnelWidth" height="$height"/></clipPath>
  </defs>
  <style>
    text { font-family: 'Source Code Pro', Consolas, 'DejaVu Sans Mono', Menlo, monospace; font-size: ${fontSize}px; fill: $($colors.text); }
    .row { animation: appear 0.6s ease-out backwards; }
    .star { animation: pop 0.4s ease-out backwards, twinkle 3.5s ease-in-out infinite; }
    .glow { animation: twinkle 4s ease-in-out infinite; }
    .car { animation: ride ${duration}s infinite; }
    .smoke { animation: puff 2.7s ease-out infinite; opacity: 0; }
    @keyframes appear { from { opacity: 0; } }
    @keyframes pop { from { opacity: 0; } }
    @keyframes twinkle { 0%, 100% { opacity: 1; } 50% { opacity: 0.35; } }
    @keyframes puff { 0% { transform: translate(0, 0); opacity: 0; } 20% { opacity: 0.9; } 100% { transform: translate(-30px, -18px); opacity: 0; } }
    @keyframes ride {
      $($keyframes -join "`n      ")
    }
    @media (prefers-reduced-motion: reduce) {
      .row, .star, .glow, .car, .smoke { animation: none; }
    }
  </style>
  <g clip-path="url(#card)">
    <rect width="100%" height="100%" fill="$background"/>
    $($lines -join "`n    ")
    <g clip-path="url(#tunnels)">
      $($carLines -join "`n      ")
    </g>
  </g>
</svg>
"@
New-Item -ItemType Directory -Force (Split-Path $OutFile -Parent) | Out-Null
[IO.File]::WriteAllText($OutFile, $svg + "`n")
"Wrote $OutFile ($width x $height)"
