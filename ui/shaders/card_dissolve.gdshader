shader_type canvas_item;

uniform float threshold: hint_range(0.0, 1.0, 0.01) = 0.36;
uniform float edge_width: hint_range(0.01, 0.45, 0.01) = 0.18;
uniform float noise_scale: hint_range(1.0, 24.0, 0.5) = 8.0;
uniform float flow_speed: hint_range(0.0, 2.0, 0.01) = 0.12;
uniform float pulse_strength: hint_range(0.0, 0.25, 0.01) = 0.06;
uniform float pulse_speed: hint_range(0.0, 8.0, 0.1) = 2.4;
uniform vec4 edge_color_inner: source_color = vec4(0.45, 0.92, 1.0, 0.92);
uniform vec4 edge_color_outer: source_color = vec4(0.94, 0.98, 1.0, 0.78);

float hash(vec2 point) {
	return fract(sin(dot(point, vec2(127.1, 311.7))) * 43758.5453123);
}

float value_noise(vec2 uv) {
	vec2 cell = floor(uv);
	vec2 local = fract(uv);
	vec2 weight = local * local * (3.0 - 2.0 * local);

	float bottom_left = hash(cell);
	float bottom_right = hash(cell + vec2(1.0, 0.0));
	float top_left = hash(cell + vec2(0.0, 1.0));
	float top_right = hash(cell + vec2(1.0, 1.0));

	float bottom = mix(bottom_left, bottom_right, weight.x);
	float top = mix(top_left, top_right, weight.x);
	return mix(bottom, top, weight.y);
}

float fbm(vec2 uv) {
	float value = 0.0;
	float amplitude = 0.5;

	for (int octave = 0; octave < 4; octave++) {
		value += value_noise(uv) * amplitude;
		uv = uv * 2.07 + vec2(7.3, 3.1);
		amplitude *= 0.5;
	}

	return value;
}

void fragment() {
	vec4 base = texture(TEXTURE, UV) * COLOR;
	if (base.a <= 0.001) {
		discard;
	}

	vec2 drifting_uv = UV * noise_scale + vec2(TIME * flow_speed, -TIME * flow_speed * 0.43);
	float noise_value = fbm(drifting_uv);
	float limit = threshold + sin(TIME * pulse_speed) * pulse_strength;
	float visibility = smoothstep(limit, limit + edge_width, noise_value);
	if (visibility <= 0.01) {
		discard;
	}

	float edge = 1.0 - smoothstep(limit + edge_width * 0.2, limit + edge_width, noise_value);
	vec3 edge_color = mix(edge_color_outer.rgb, edge_color_inner.rgb, edge);
	float edge_alpha = max(edge_color_inner.a, edge_color_outer.a) * edge;

	base.rgb = mix(base.rgb, edge_color, edge_alpha);
	base.a *= visibility;
	COLOR = base;
}
