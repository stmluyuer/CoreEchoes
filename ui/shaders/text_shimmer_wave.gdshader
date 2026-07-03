shader_type canvas_item;

// #0C2950 深蓝底色
uniform vec4 base_color: source_color = vec4(0.047, 0.161, 0.314, 1.0);
// 波光亮色
uniform vec4 shimmer_color: source_color = vec4(0.22, 0.52, 0.82, 1.0);

// 光波扫过速度与宽度
uniform float shimmer_speed: hint_range(0.1, 2.0) = 0.4;
uniform float wave_width: hint_range(0.05, 0.5) = 0.2;

// 文字波浪扭动
uniform float wave_amplitude: hint_range(0.0, 0.03) = 0.012;
uniform float wave_frequency: hint_range(1.0, 15.0) = 5.0;
uniform float wave_speed: hint_range(0.5, 5.0) = 2.0;

void fragment() {
    // 1. 波浪扭动：每个字符沿 Y 方向做正弦偏移
    float wave_offset = sin(UV.x * wave_frequency * TAU + TIME * wave_speed) * wave_amplitude;
    vec2 uv = UV + vec2(0.0, wave_offset);
    vec4 tex = texture(TEXTURE, uv);

    // 2. 光波扫过
    float t = fract(TIME * shimmer_speed);
    float pad = wave_width * 2.0;
    float wave_center = t * (1.0 + pad * 2.0) - pad;
    float dist = abs(UV.x - wave_center);
    float shimmer = smoothstep(wave_width, 0.0, dist);

    vec3 color = mix(base_color.rgb, shimmer_color.rgb, shimmer);

    COLOR = vec4(color, tex.a);
}
