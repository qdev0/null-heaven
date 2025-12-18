shader_type canvas_item;
render_mode unshaded;

// Controls
uniform float disc_radius   = 0.5; // 0..0.5; 0.5 = full rect
uniform float saturation    = 1.3; // >1 = stronger color
uniform float brightness    = 1.2; // overall brightness
uniform float radial_power  = 1.2; // how fast it fades toward the edge

// HSV → RGB
vec3 hsv2rgb(vec3 c) {
    vec3 rgb = clamp(
        abs(mod(c.x * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0,
        0.0,
        1.0
    );
    rgb = rgb * rgb * (3.0 - 2.0 * rgb); // smooth-ish
    return c.z * mix(vec3(1.0), rgb, c.y);
}

void fragment() {
    vec2 p = UV - vec2(0.5);
    float r = length(p);

    // Circular mask
    float edge = smoothstep(disc_radius, disc_radius + 0.02, r);
    if (edge >= 1.0) {
        discard;
    }

    // Angle-based hue (static color wheel)
    float angle = atan(p.y, p.x);           // -PI..PI
    float hue   = angle / 6.2831853 + 0.5;  // → 0..1

    // Radial brightness (brighter in center, darker at edge)
    float v = pow(1.0 - r / disc_radius, radial_power) * brightness;
    v = max(v, 0.0);

    vec3 rgb = hsv2rgb(vec3(hue, saturation, v));
    rgb = clamp(rgb, 0.0, 1.0);

    float alpha = 1.0 - edge;
    COLOR = vec4(rgb, alpha);
}
