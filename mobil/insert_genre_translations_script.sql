INSERT INTO genre_translation (genre_id, name, language_code, description, created_at, updated_at)
VALUES
-- POP
(1, 'Pop', 'en', 'Modern, catchy mainstream popular music.', NOW(), NOW()),
(1, 'Pop', 'tr', 'Modern ve akılda kalıcı ana akım pop müzik.', NOW(), NOW()),

-- DANCE POP
(2, 'Dance Pop', 'en', 'Upbeat, danceable pop tracks.', NOW(), NOW()),
(2, 'Dance Pop', 'tr', 'Dans edilebilir enerjik pop parçaları.', NOW(), NOW()),

-- INDIE POP
(3, 'Indie Pop', 'en', 'Independent melodic pop.', NOW(), NOW()),
(3, 'Indie Pop', 'tr', 'Melodik ve bağımsız pop tınıları.', NOW(), NOW()),

-- SYNTH POP
(4, 'Synth Pop', 'en', 'Electronic, synth-driven pop.', NOW(), NOW()),
(4, 'Synth Pop', 'tr', 'Elektronik ve synth odaklı pop.', NOW(), NOW()),

-- ROCK
(5, 'Rock', 'en', 'Guitar-driven energetic rock.', NOW(), NOW()),
(5, 'Rock', 'tr', 'Gitar odaklı enerjik rock müziği.', NOW(), NOW()),

-- ALTERNATIVE ROCK
(6, 'Alternative Rock', 'en', 'Non-mainstream experimental rock.', NOW(), NOW()),
(6, 'Alternatif Rock', 'tr', 'Deneysel ve ana akım dışı rock.', NOW(), NOW()),

-- INDIE ROCK
(7, 'Indie Rock', 'en', 'Independent raw rock sound.', NOW(), NOW()),
(7, 'Indie Rock', 'tr', 'Bağımsız ve daha ham rock tınıları.', NOW(), NOW()),

-- HARD ROCK
(8, 'Hard Rock', 'en', 'Powerful guitars and vocals.', NOW(), NOW()),
(8, 'Hard Rock', 'tr', 'Güçlü gitarlar ve baskın vokaller.', NOW(), NOW()),

-- PUNK ROCK
(9, 'Punk Rock', 'en', 'Fast and rebellious rock.', NOW(), NOW()),
(9, 'Punk Rock', 'tr', 'Hızlı ve asi rock müziği.', NOW(), NOW()),

-- METAL
(10, 'Metal', 'en', 'Heavy riffs and aggressive tones.', NOW(), NOW()),
(10, 'Metal', 'tr', 'Ağır riffler ve agresif tonlar.', NOW(), NOW()),

-- HEAVY METAL
(11, 'Heavy Metal', 'en', 'Classic powerful metal.', NOW(), NOW()),
(11, 'Heavy Metal', 'tr', 'Güçlü klasik metal.', NOW(), NOW()),

-- THRASH METAL
(12, 'Thrash Metal', 'en', 'Fast and aggressive metal.', NOW(), NOW()),
(12, 'Thrash Metal', 'tr', 'Hızlı ve saldırgan metal.', NOW(), NOW()),

-- METALCORE
(13, 'Metalcore', 'en', 'Metal + hardcore fusion.', NOW(), NOW()),
(13, 'Metalcore', 'tr', 'Metal ve hardcore karışımı.', NOW(), NOW()),

-- ELECTRONIC
(14, 'Electronic', 'en', 'Electronic music spectrum.', NOW(), NOW()),
(14, 'Elektronik', 'tr', 'Geniş elektronik müzik yelpazesi.', NOW(), NOW()),

-- HOUSE
(15, 'House', 'en', 'Groovy club beats.', NOW(), NOW()),
(15, 'House', 'tr', 'Groovy kulüp ritimleri.', NOW(), NOW()),

-- TECHNO
(16, 'Techno', 'en', 'Repetitive hypnotic beats.', NOW(), NOW()),
(16, 'Tekno', 'tr', 'Tekrarlayan hipnotik elektronik ritimler.', NOW(), NOW()),

-- TRANCE
(17, 'Trance', 'en', 'Melodic euphoric EDM.', NOW(), NOW()),
(17, 'Trance', 'tr', 'Melodik ve yükseltici EDM.', NOW(), NOW()),

-- DRUM & BASS
(18, 'Drum & Bass', 'en', 'Very fast breakbeats.', NOW(), NOW()),
(18, 'Drum & Bass', 'tr', 'Hızlı breakbeat ritimleri.', NOW(), NOW()),

-- DUBSTEP
(19, 'Dubstep', 'en', 'Heavy bass drops.', NOW(), NOW()),
(19, 'Dubstep', 'tr', 'Güçlü bas efektleri.', NOW(), NOW()),

-- HIP-HOP
(20, 'Hip-Hop', 'en', 'Rap, beats and urban culture.', NOW(), NOW()),
(20, 'Hip-Hop', 'tr', 'Rap, beat ve sokak kültürü.', NOW(), NOW()),

-- TRAP
(21, 'Trap', 'en', '808-heavy rap style.', NOW(), NOW()),
(21, 'Trap', 'tr', '808 ağırlıklı modern rap.', NOW(), NOW()),

-- LO-FI HIPHOP
(22, 'Lo-fi Hip-Hop', 'en', 'Chill dusty beats.', NOW(), NOW()),
(22, 'Lo-fi Hip-Hop', 'tr', 'Sakin lo-fi beatler.', NOW(), NOW()),

-- R&B
(23, 'R&B', 'en', 'Smooth soulful vocals.', NOW(), NOW()),
(23, 'R&B', 'tr', 'Yumuşak ve duygulu vokaller.', NOW(), NOW()),

-- SOUL
(24, 'Soul', 'en', 'Emotionally expressive music.', NOW(), NOW()),
(24, 'Soul', 'tr', 'Duygulu vokal odaklı müzik.', NOW(), NOW()),

-- JAZZ
(25, 'Jazz', 'en', 'Improvisation-based music.', NOW(), NOW()),
(25, 'Caz', 'tr', 'Doğaçlama ağırlıklı caz müziği.', NOW(), NOW()),

-- SMOOTH JAZZ
(26, 'Smooth Jazz', 'en', 'Soft melodic jazz.', NOW(), NOW()),
(26, 'Smooth Jazz', 'tr', 'Yumuşak ve melodik caz.', NOW(), NOW()),

-- BLUES
(27, 'Blues', 'en', 'Emotional guitar-driven music.', NOW(), NOW()),
(27, 'Blues', 'tr', 'Duygusal gitar ağırlıklı blues.', NOW(), NOW()),

-- CLASSICAL
(28, 'Classical', 'en', 'Orchestral symphonic music.', NOW(), NOW()),
(28, 'Klasik', 'tr', 'Senfonik klasik müzik.', NOW(), NOW()),

-- PIANO
(29, 'Piano', 'en', 'Solo piano pieces.', NOW(), NOW()),
(29, 'Piyano', 'tr', 'Solo piyano eserleri.', NOW(), NOW()),

-- SOUNDTRACK
(30, 'Soundtrack', 'en', 'Film & game scores.', NOW(), NOW()),
(30, 'Soundtrack', 'tr', 'Film ve oyun müzikleri.', NOW(), NOW()),

-- AMBIENT
(31, 'Ambient', 'en', 'Atmospheric music.', NOW(), NOW()),
(31, 'Ambient', 'tr', 'Atmosferik müzik.', NOW(), NOW()),

-- CHILL
(32, 'Chill', 'en', 'Relaxed calm vibes.', NOW(), NOW()),
(32, 'Chill', 'tr', 'Sakin ve rahatlatıcı tınılar.', NOW(), NOW()),

-- LO-FI BEATS
(33, 'Lo-fi Beats', 'en', 'Soft dusty beats.', NOW(), NOW()),
(33, 'Lo-fi Tınılar', 'tr', 'Yumuşak lo-fi beatler.', NOW(), NOW()),

-- WORLD
(34, 'World', 'en', 'Global cultural music.', NOW(), NOW()),
(34, 'Dünya Müziği', 'tr', 'Kültürel dünya müzikleri.', NOW(), NOW()),

-- LATIN
(35, 'Latin', 'en', 'Latin rhythms and dance.', NOW(), NOW()),
(35, 'Latin', 'tr', 'Latin ritimleri ve dans müzikleri.', NOW(), NOW()),

-- K-POP
(36, 'K-Pop', 'en', 'Modern polished Korean pop.', NOW(), NOW()),
(36, 'K-Pop', 'tr', 'Modern Kore pop müziği.', NOW(), NOW()),

-- TURKISH POP
(37, 'Turkish Pop', 'en', 'Contemporary Turkish pop songs.', NOW(), NOW()),
(37, 'Türkçe Pop', 'tr', 'Güncel Türkçe pop müzik.', NOW(), NOW()),

-- TURKISH ROCK
(38, 'Turkish Rock', 'en', 'Rock with Turkish lyrics.', NOW(), NOW()),
(38, 'Türkçe Rock', 'tr', 'Türkçe sözlü rock müzik.', NOW(), NOW());
