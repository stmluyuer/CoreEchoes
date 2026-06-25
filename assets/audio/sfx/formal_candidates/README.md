# 正式音频候选

本目录收纳 `assetstemp/www` 中尚未能安全绑定到现有 AUD 表或运行时事件的唯一正式音频。

这些文件已经进入项目资源区，但不在 `assets/data/presentation/audio_manifest.json` 中默认播放。确认用途后，再将它们改名迁入对应语义路径，或新增明确的 `AudioManager` 播放 ID。

## 当前候选

| 文件 | 来源 | 当前判断 |
|---|---|---|
| `p_key_heartbeat_normal_speed.mp3` | `assetstemp/www/aud022(常速).mp3` | P 键心跳常速备选；`心跳，常态速度.mp3` 与它完全相同。 |
| `aud03_unmapped.wav` | `assetstemp/www/aud03.wav` | 命名不足以确认是 AUD-003 还是 AUD-030，暂不绑定。 |
| `designed_gunshot_pistol_reverb.wav` | `assetstemp/www/DesignedGunshot_Pistol1_Reverb.wav` | 枪声候选；当前玩法事件表没有明确枪械事件。 |
| `designed_punch_1.wav` | `assetstemp/www/DesignedPunch1.wav` | 拳击 / 受击候选，需确认是否用于玩家受伤、敌人受伤或通用打击。 |
| `punch_2.wav` | `assetstemp/www/punch_2.wav` | 拳击 / 受击候选，需确认是否用于玩家受伤、敌人受伤或通用打击。 |

## 重复源文件

- `assetstemp/www/35.wav` 与 `assetstemp/www/aud035.wav` 完全相同，已通过 `ending_death_stinger.wav` 接入。
- `assetstemp/www/心跳，常态速度.mp3` 与 `assetstemp/www/aud022(常速).mp3` 完全相同，已用 `p_key_heartbeat_normal_speed.mp3` 归档。
- `assetstemp/www/EM_ICE_CAST_SPELL_SOFT_01 (1).wav` 与 `assetstemp/www/aud012.wav` 完全相同，已通过 `heat_down.wav` 接入。
