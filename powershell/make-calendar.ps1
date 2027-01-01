<#
.SYNOPSIS
    Draws the animated Advent of Code calendar shown in the root README.
.DESCRIPTION
    Writes an SVG with one line of text art per day. The days appear one by one, then their
    stars appear and keep twinkling. GitHub shows SVG animations in a README; JavaScript would
    not run there. Change the art below and run the script again to update the picture.
.EXAMPLE
    ./powershell/make-calendar.ps1
#>
param([string] $OutFile = (Join-Path (Split-Path $PSScriptRoot -Parent) 'docs/calendar.svg'))

# Colors in the style of a dark terminal.
$colors = @{
    text = '#cccccc'; dim = '#5c5c7a'; green = '#00cc00'; brown = '#a0522d'; red = '#ff4444'
    orange = '#ff9900'; yellow = '#ffff66'; lime = '#99ff66'; blue = '#5c8fff'; violet = '#cc66ff'
    white = '#ffffff'; gold = '#ffff66'
}

# One line of art per day: a small scene from that day's puzzle.
$dayLines = @(
    "dim= '  .   '   ¦brown=|_n_|¦dim=   .  ' ~dust~ '  .  ¦text=[==]"
    "green= ,,,, ¦red=o¦dim=-¦orange=o¦dim=-¦yellow=o¦dim=-¦lime=o¦dim=-¦blue=o¦dim=-¦violet=o¦dim=-¦white=[]¦green=  ,,,, ,,,"
    "green= /\ /\  ¦dim=~ ~ ~ fog ~ ~ ~¦green=  /\  /\ /\"
    "blue= ~ ~ ~ ¦brown==|=|=|=|=|=¦white= || ||| | ?| ¦blue=~ ~"
    "text= _|^^|_ ¦white=[7][8][9]¦red= *¦dim= ~~ ¦yellow=0 -> 9999"
    "text= ===¦yellow= . . . . . . ¦text===== ¦white=>-o-<¦dim=  ( )"
    "red=  /\  ¦orange=~~~ lava ~~~¦brown=  --|¦red=   X"
    "text= /\/\/\ ¦white=h g t d c w s¦text= /\/\/\"
    "green= F-7 L-J |¦white= (@) ¦brown=\/¦green= F--7 L--J"
    "blue= ~ ~ ¦white=@ . . . S¦blue= ~ ~ ~ ¦white=@ . . S¦blue= ~"
    "brown= [#][#][#] ¦text=acc = 2026¦brown= [#][#]"
    "text= [ [ [ ¦yellow=*¦text= ] ] ] ¦dim= 19^10 rooms"
)
# Each piece is "color=text"; split at the first = only, because the art itself contains =.
$days = foreach ($dayLine in $dayLines) {
    , @($dayLine -split '¦' | ForEach-Object { , ($_ -split '=', 2) })
}
$artWidth = ($days | ForEach-Object { ($_ | ForEach-Object { $_[1].Length } | Measure-Object -Sum).Sum } | Measure-Object -Maximum).Maximum + 2
$fontSize = 15; $lineHeight = 23; $charWidth = 9.2; $margin = 24
$columns = $artWidth + 7
$width = [int]($columns * $charWidth + 2 * $margin)
$height = [int](($days.Count + 5) * $lineHeight + 2 * $margin)

function Escape([string] $text) { [Security.SecurityElement]::Escape($text) }
function Piece([string] $text, [string] $color) { "<tspan fill=""$($colors[$color])"">$(Escape $text)</tspan>" }

$rowDelay = 0.35; $firstRow = 0.6
$lines = New-Object System.Collections.Generic.List[string]
$y = $margin + $lineHeight

# Title with a twinkling star.
$lines.Add("<text x=""$margin"" y=""$y"" class=""row"" style=""animation-delay:0.1s"" xml:space=""preserve"">" +
    "<tspan class=""star"" style=""animation-delay:0.1s,0.5s"" fill=""$($colors.gold)"">*</tspan>" +
    (Piece '  Advent of Code 2026' 'green') + (Piece '  in C#' 'dim') + "</text>")
$y += 2 * $lineHeight

for ($index = 0; $index -lt $days.Count; $index++) {
    $day = $index + 1
    $art = ($days[$index] | ForEach-Object { $_[1] }) -join ''
    $padding = ' ' * ($artWidth - $art.Length)
    $appear = [math]::Round($firstRow + $index * $rowDelay, 2)
    $starPop = [math]::Round($appear + 0.25, 2)
    $twinkle = [math]::Round($firstRow + $days.Count * $rowDelay + 0.6 + ($index % 5) * 0.7, 2)
    $pieces = ($days[$index] | ForEach-Object { Piece $_[1] $_[0] }) -join ''
    $label = Piece ("{0,3} " -f $day) 'text'
    $stars = "<tspan class=""star"" style=""animation-delay:${starPop}s,${twinkle}s"" fill=""$($colors.gold)"">**</tspan>"
    $lines.Add("<text x=""$margin"" y=""$y"" class=""row"" style=""animation-delay:${appear}s"" xml:space=""preserve"">$pieces$(Escape $padding)$label$stars</text>")
    $y += $lineHeight
}

$y += $lineHeight
$footerDelay = [math]::Round($firstRow + $days.Count * $rowDelay + 0.3, 2)
$lines.Add("<text x=""$margin"" y=""$y"" class=""row"" style=""animation-delay:${footerDelay}s"" xml:space=""preserve"">" +
    (Piece 'All ' 'text') + "<tspan fill=""$($colors.gold)"">24</tspan>" + (Piece ' stars collected' 'text') + "</text>")

$svg = @"
<svg xmlns="http://www.w3.org/2000/svg" width="$width" height="$height" viewBox="0 0 $width $height" role="img" aria-label="Advent of Code 2026 calendar: all 12 days solved, 24 stars">
  <style>
    text { font-family: 'Source Code Pro', Consolas, 'DejaVu Sans Mono', Menlo, monospace; font-size: ${fontSize}px; fill: $($colors.text); }
    .row { animation: appear 0.6s ease-out backwards; }
    .star { animation: pop 0.4s ease-out backwards, twinkle 3.5s ease-in-out infinite; }
    @keyframes appear { from { opacity: 0; } }
    @keyframes pop { from { opacity: 0; } }
    @keyframes twinkle { 0%, 100% { opacity: 1; } 50% { opacity: 0.3; } }
    @media (prefers-reduced-motion: reduce) { .row, .star { animation: none; } }
  </style>
  <rect width="100%" height="100%" rx="10" fill="#0f0f23"/>
  $($lines -join "`n  ")
</svg>
"@
New-Item -ItemType Directory -Force (Split-Path $OutFile -Parent) | Out-Null
[IO.File]::WriteAllText($OutFile, $svg + "`n")
"Wrote $OutFile ($width x $height, art width $artWidth)"
