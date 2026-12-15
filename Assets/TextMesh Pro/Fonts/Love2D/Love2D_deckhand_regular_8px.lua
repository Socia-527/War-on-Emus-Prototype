-- Love2D_deckhand_regular_8px.lua - the font "Deckhand" as a LOVE (Love2D) ImageFont, 8 px tall.
-- Written by Font Rascal from deckhand_regular.aseprite; its picture is Love2D_deckhand_regular_8px.png.
--
--     local font = require("Love2D_deckhand_regular_8px")   -- in a folder: require("fonts.Love2D_deckhand_regular_8px")
--     love.graphics.setFont(font)
--
-- The glyphs are white, so love.graphics.setColor tints them. Crisp at
-- whole-number scales: 8, 16, 24 px... (love.graphics.scale(2), (3)...).

-- The folder require found this file in ("fonts"), or nil at the top:
-- the picture sits beside it, and LOVE wants its path from the top.
local folder = (...):match("^(.*)%.")
local picture = "Love2D_deckhand_regular_8px.png"
if folder then picture = folder:gsub("%.", "/") .. "/" .. picture end

-- Every character in the picture, left to right.
local glyphs = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~ ¡¢£¤¥¦§¨©ª«¬­®¯°±²³´µ¶·¸¹º»¼½¾¿ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖ×ØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýþÿŒœŠšŸŽžƒˆ˜–—‘’‚“”„†‡•…‰‹›€™"

-- 1 = the font's spacing: empty columns LOVE adds after each glyph.
local font = love.graphics.newImageFont(picture, glyphs, 1)
font:setFilter("nearest", "nearest")   -- scaled up, pixels stay square instead of blurring
return font
