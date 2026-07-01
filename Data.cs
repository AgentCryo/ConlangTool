using System.Collections.Generic;

public static class Data
{
    public static readonly Dictionary<string, (string GridName, int Row, int Col)> Ipa =
        new() {
            // VOWELS

            ["i"] = ("VowelGrid", 1, 0),
            ["y"] = ("VowelGrid", 1, 0),
            ["ɨ"] = ("VowelGrid", 1, 1),
            ["ʉ"] = ("VowelGrid", 1, 1),
            ["ɯ"] = ("VowelGrid", 1, 2),
            ["u"] = ("VowelGrid", 1, 2),

            ["ɪ"] = ("VowelGrid", 2, 0),
            ["ʏ"] = ("VowelGrid", 2, 0),
            ["ʊ"] = ("VowelGrid", 2, 2),

            ["e"] = ("VowelGrid", 3, 0),
            ["ø"] = ("VowelGrid", 3, 0),
            ["ɘ"] = ("VowelGrid", 3, 1),
            ["ɵ"] = ("VowelGrid", 3, 1),
            ["ɤ"] = ("VowelGrid", 3, 2),
            ["o"] = ("VowelGrid", 3, 2),

            ["ə"] = ("VowelGrid", 4, 1),
            ["ɐ"] = ("VowelGrid", 4, 1),

            ["ɛ"] = ("VowelGrid", 5, 0),
            ["œ"] = ("VowelGrid", 5, 0),
            ["ɜ"] = ("VowelGrid", 5, 1),
            ["ɞ"] = ("VowelGrid", 5, 1),
            ["ʌ"] = ("VowelGrid", 5, 2),
            ["ɔ"] = ("VowelGrid", 5, 2),

            ["æ"] = ("VowelGrid", 6, 0),
            ["a"] = ("VowelGrid", 6, 0),
            ["ɶ"] = ("VowelGrid", 6, 0),
            ["ɑ"] = ("VowelGrid", 6, 2),
            ["ɒ"] = ("VowelGrid", 6, 2),

            // PULMONIC CONSONANTS

            // Plosives
            ["p"] = ("PulmonicGrid", 1, 1),
            ["b"] = ("PulmonicGrid", 1, 2),
            ["t̪"] = ("PulmonicGrid", 1, 5),
            ["d̪"] = ("PulmonicGrid", 1, 6),
            ["t"] = ("PulmonicGrid", 1, 7),
            ["d"] = ("PulmonicGrid", 1, 8),
            ["ʈ"] = ("PulmonicGrid", 1, 11),
            ["ɖ"] = ("PulmonicGrid", 1, 12),
            ["c"] = ("PulmonicGrid", 1, 13),
            ["ɟ"] = ("PulmonicGrid", 1, 14),
            ["k"] = ("PulmonicGrid", 1, 15),
            ["g"] = ("PulmonicGrid", 1, 16),
            ["q"] = ("PulmonicGrid", 1, 17),
            ["ɢ"] = ("PulmonicGrid", 1, 18),
            ["ʔ"] = ("PulmonicGrid", 1, 21),

            // Nasals
            ["m"] = ("PulmonicGrid", 2, 2),
            ["ɱ"] = ("PulmonicGrid", 2, 4),
            ["n̪"] = ("PulmonicGrid", 2, 6),
            ["n"] = ("PulmonicGrid", 2, 8),
            ["ɳ"] = ("PulmonicGrid", 2, 12),
            ["ɲ"] = ("PulmonicGrid", 2, 14),
            ["ŋ"] = ("PulmonicGrid", 2, 16),
            ["ɴ"] = ("PulmonicGrid", 2, 18),

            // Trills
            ["ʙ"] = ("PulmonicGrid", 3, 2),
            ["r"] = ("PulmonicGrid", 3, 8),
            ["ʀ"] = ("PulmonicGrid", 3, 18),

            // Taps/Flaps
            ["ɾ"] = ("PulmonicGrid", 4, 8),
            ["ɽ"] = ("PulmonicGrid", 4, 12),

            // Fricatives
            ["ɸ"] = ("PulmonicGrid", 5, 1),
            ["β"] = ("PulmonicGrid", 5, 2),
            ["f"] = ("PulmonicGrid", 5, 3),
            ["v"] = ("PulmonicGrid", 5, 4),
            ["θ"] = ("PulmonicGrid", 5, 5),
            ["ð"] = ("PulmonicGrid", 5, 6),
            ["s"] = ("PulmonicGrid", 5, 7),
            ["z"] = ("PulmonicGrid", 5, 8),
            ["ʃ"] = ("PulmonicGrid", 5, 9),
            ["ʒ"] = ("PulmonicGrid", 5, 10),
            ["ʂ"] = ("PulmonicGrid", 5, 11),
            ["ʐ"] = ("PulmonicGrid", 5, 12),
            ["ç"] = ("PulmonicGrid", 5, 13),
            ["ʝ"] = ("PulmonicGrid", 5, 14),
            ["x"] = ("PulmonicGrid", 5, 15),
            ["ɣ"] = ("PulmonicGrid", 5, 16),
            ["χ"] = ("PulmonicGrid", 5, 17),
            ["ʁ"] = ("PulmonicGrid", 5, 18),
            ["ħ"] = ("PulmonicGrid", 5, 19),
            ["ʕ"] = ("PulmonicGrid", 5, 20),
            ["h"] = ("PulmonicGrid", 5, 21),
            ["ɦ"] = ("PulmonicGrid", 5, 22),

            // Lateral fricatives
            ["ɬ"] = ("PulmonicGrid", 6, 7),
            ["ɮ"] = ("PulmonicGrid", 6, 8),

            // Approximants
            ["ʋ"] = ("PulmonicGrid", 7, 3),
            ["ɹ"] = ("PulmonicGrid", 7, 8),
            ["ɻ"] = ("PulmonicGrid", 7, 12),
            ["j"] = ("PulmonicGrid", 7, 13),
            ["ɰ"] = ("PulmonicGrid", 7, 15),

            // Lateral Approximants
            ["l"] = ("PulmonicGrid", 8, 8),
            ["ɭ"] = ("PulmonicGrid", 8, 12),
            ["ʎ"] = ("PulmonicGrid", 8, 13),
            ["ʟ"] = ("PulmonicGrid", 8, 16),

            // NON‑PULMONIC CONSONANTS
            ["ɓ"] = ("NonPulmonicPanel", 0, 0),
            ["ɗ"] = ("NonPulmonicPanel", 0, 0),
            ["ʄ"] = ("NonPulmonicPanel", 0, 0),
            ["ɠ"] = ("NonPulmonicPanel", 0, 0),
            ["ʛ"] = ("NonPulmonicPanel", 0, 0),

            ["ʘ"] = ("NonPulmonicPanel", 0, 0),
            ["ǀ"] = ("NonPulmonicPanel", 0, 0),
            ["ǁ"] = ("NonPulmonicPanel", 0, 0),
            ["ǂ"] = ("NonPulmonicPanel", 0, 0),
            ["ǃ"] = ("NonPulmonicPanel", 0, 0),

            // DIACRITICS
            ["̃"] = ("DiacriticsPanel", 0, 0),
            ["̥"] = ("DiacriticsPanel", 0, 0),
            ["̬"] = ("DiacriticsPanel", 0, 0),
            ["̹"] = ("DiacriticsPanel", 0, 0),
            ["̜"] = ("DiacriticsPanel", 0, 0),
            ["̟"] = ("DiacriticsPanel", 0, 0),
            ["̠"] = ("DiacriticsPanel", 0, 0),
            ["̈"] = ("DiacriticsPanel", 0, 0),
            ["̽"] = ("DiacriticsPanel", 0, 0),
            ["̚"] = ("DiacriticsPanel", 0, 0),
            ["̤"] = ("DiacriticsPanel", 0, 0),
            ["̰"] = ("DiacriticsPanel", 0, 0),
            ["̯"] = ("DiacriticsPanel", 0, 0),
            ["̩"] = ("DiacriticsPanel", 0, 0),
            ["̪"] = ("DiacriticsPanel", 0, 0),
            ["̺"] = ("DiacriticsPanel", 0, 0),
            ["̻"] = ("DiacriticsPanel", 0, 0),
            ["̞"] = ("DiacriticsPanel", 0, 0),
            ["̝"] = ("DiacriticsPanel", 0, 0),
            ["̘"] = ("DiacriticsPanel", 0, 0),
            ["̙"] = ("DiacriticsPanel", 0, 0),
            ["̚"] = ("DiacriticsPanel", 0, 0),

            // SUPRASEGMENTALS
            ["ˈ"] = ("SuprasegmentalsPanel", 0, 0),
            ["ˌ"] = ("SuprasegmentalsPanel", 0, 0),
            ["ː"] = ("SuprasegmentalsPanel", 0, 0),
            ["ˑ"] = ("SuprasegmentalsPanel", 0, 0),
            ["̆"] = ("SuprasegmentalsPanel", 0, 0),
            ["̋"] = ("SuprasegmentalsPanel", 0, 0),
            ["̀"] = ("SuprasegmentalsPanel", 0, 0),
            ["́"] = ("SuprasegmentalsPanel", 0, 0),
            ["̂"] = ("SuprasegmentalsPanel", 0, 0),
            ["̌"] = ("SuprasegmentalsPanel", 0, 0),

            // DIPHTHONGS
            ["ai"] = ("DiphthongsPanel", 0, 0),
            ["ei"] = ("DiphthongsPanel", 0, 0),
            ["oi"] = ("DiphthongsPanel", 0, 0),
            ["au"] = ("DiphthongsPanel", 0, 0),
            ["ou"] = ("DiphthongsPanel", 0, 0),
            ["iu"] = ("DiphthongsPanel", 0, 0),
            ["ui"] = ("DiphthongsPanel", 0, 0),

            // OTHER IPA SYMBOLS
            ["ʍ"] = ("OtherPanel", 0, 0),
            ["ɥ"] = ("OtherPanel", 0, 0),
            ["ʜ"] = ("OtherPanel", 0, 0),
            ["ʢ"] = ("OtherPanel", 0, 0),
            ["ʡ"] = ("OtherPanel", 0, 0),
            ["ɕ"] = ("OtherPanel", 0, 0),
            ["ʑ"] = ("OtherPanel", 0, 0),
            ["ɺ"] = ("OtherPanel", 0, 0),
            ["ɧ"] = ("OtherPanel", 0, 0),
        };
}
