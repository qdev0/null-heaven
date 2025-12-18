shader_type canvas_item;
render_mode blend_mix, unshaded;

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

// Circle + lensing parameters
uniform float radius        = 0.35; // 0..0.5 relative to rect
uniform float feather       = 0.02;
uniform float lens_strength = 0.06; // LOWER than before
uniform float lens_mix      = 0.4;  // 0 = no lens, 1 = full lens

void fragment() {
    vec2 uv = UV;
    vec2 p = uv - vec2(0.5);
    float r = length(p);

    // Circular mask
    float disc = 1.0 - smoothstep(radius, radius + feather, r);
    if (disc <= 0.0) {
        discard;
    }

    // Simple radial lensing: stronger near center
    float falloff = 1.0 - smoothstep(0.0, radius, r);
    float bend = lens_strength * falloff;

    vec2 dir = normalize(p);
    vec2 offset = dir * bend;

    // Undistorted screen
    vec2 suv = SCREEN_UV;
    vec4 base_col   = texture(SCREEN_TEXTURE, suv);
    // Distorted screen
    vec4 lensed_col = texture(SCREEN_TEXTURE, suv + offset);

    // Blend between base and lensed
    vec4 col = mix(base_col, lensed_col, lens_mix);

    // Slight transparency so you still see it overlaying
    COLOR = vec4(col.rgb, disc * 0.9);
}
