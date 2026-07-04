shader_type canvas_item;

const int SAMPLE_COUNT = 16;

uniform vec4 glow_color: source_color = vec4(0.34, 0.90, 1.0, 0.78);
uniform float radius: hint_range(1.0, 12.0, 0.5) = 6.0;
uniform float intensity: hint_range(0.0, 2.0, 0.05) = 1.0;
uniform float pulse_strength: hint_range(0.0, 0.5, 0.01) = 0.16;
uniform float pulse_speed: hint_range(0.0, 8.0, 0.1) = 3.2;

void fragment() {
	vec4 base = texture(TEXTURE, UV);
	float sampled_alpha = 0.0;

	for (int i = 0; i < SAMPLE_COUNT; i++) {
		float angle = float(i) / float(SAMPLE_COUNT) * TAU;
		vec2 offset = vec2(cos(angle), sin(angle)) * TEXTURE_PIXEL_SIZE * radius;
		sampled_alpha = max(sampled_alpha, texture(TEXTURE, clamp(UV + offset, vec2(0.0), vec2(1.0))).a);
	}

	float edge_alpha = max(sampled_alpha - base.a, 0.0);
	float pulse = 1.0 + sin(TIME * pulse_speed) * pulse_strength;
	float alpha = smoothstep(0.0, 0.9, edge_alpha) * glow_color.a * intensity * pulse;
	COLOR = vec4(glow_color.rgb, alpha);
}
