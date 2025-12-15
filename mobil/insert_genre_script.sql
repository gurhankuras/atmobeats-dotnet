INSERT INTO genre ("key", seed, parent_genre_id, is_active, created_at, updated_at)
VALUES
-- POP ve alt türler
('pop',              'pop',       NULL, TRUE, NOW(), NOW()),
('dance_pop',        'pop',       1,    TRUE, NOW(), NOW()),
('indie_pop',        'pop',       1,    TRUE, NOW(), NOW()),
('synth_pop',        'pop',       1,    TRUE, NOW(), NOW()),

-- ROCK
('rock',             'rock',      NULL, TRUE, NOW(), NOW()),
('alternative_rock', 'rock',      5,    TRUE, NOW(), NOW()),
('indie_rock',       'rock',      5,    TRUE, NOW(), NOW()),
('hard_rock',        'rock',      5,    TRUE, NOW(), NOW()),
('punk_rock',        'rock',      5,    TRUE, NOW(), NOW()),

-- METAL
('metal',            'metal',     NULL, TRUE, NOW(), NOW()),
('heavy_metal',      'metal',     10,   TRUE, NOW(), NOW()),
('thrash_metal',     'metal',     10,   TRUE, NOW(), NOW()),
('metalcore',        'metal',     10,   TRUE, NOW(), NOW()),

-- ELECTRONIC
('electronic',       'edm',       NULL, TRUE, NOW(), NOW()),
('house',            'house',     14,   TRUE, NOW(), NOW()),
('techno',           'techno',    14,   TRUE, NOW(), NOW()),
('trance',           'trance',    14,   TRUE, NOW(), NOW()),
('drum_and_bass',    'drum-and-bass', 14, TRUE, NOW(), NOW()),
('dubstep',          'dubstep',   14,   TRUE, NOW(), NOW()),

-- HIPHOP / R&B
('hiphop',           'hip-hop',   NULL, TRUE, NOW(), NOW()),
('trap',             'hip-hop',   20,   TRUE, NOW(), NOW()),
('lofi_hiphop',      'chill',     20,   TRUE, NOW(), NOW()),
('rnb',              'r-n-b',     NULL, TRUE, NOW(), NOW()),
('soul',             'soul',      23,   TRUE, NOW(), NOW()),

-- JAZZ / BLUES
('jazz',             'jazz',      NULL, TRUE, NOW(), NOW()),
('smooth_jazz',      'jazz',      25,   TRUE, NOW(), NOW()),
('blues',            'blues',     NULL, TRUE, NOW(), NOW()),

-- CLASSICAL
('classical',        'classical', NULL, TRUE, NOW(), NOW()),
('piano',            'classical', 28,   TRUE, NOW(), NOW()),
('soundtrack',       'soundtrack',28,   TRUE, NOW(), NOW()),

-- AMBIENT / CHILL / LOFI
('ambient',          'ambient',   NULL, TRUE, NOW(), NOW()),
('chill',            'chill',     31,   TRUE, NOW(), NOW()),
('lofi_beats',       'chill',     31,   TRUE, NOW(), NOW()),

-- WORLD / LATIN / KPOP / TURKISH
('world',            'world',     NULL, TRUE, NOW(), NOW()),
('latin',            'latin',     34,   TRUE, NOW(), NOW()),
('kpop',             'k-pop',     34,   TRUE, NOW(), NOW()),
('turkish_pop',      'pop',       34,   TRUE, NOW(), NOW()),
('turkish_rock',     'rock',      34,   TRUE, NOW(), NOW());
