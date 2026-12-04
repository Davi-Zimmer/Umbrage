#version 330

in vec2 fragUV;
in vec4 fragColor;
in float fragPhase;
in float fragBrightness;

uniform float time;

out vec4 finalColor;

void main()
{
    vec2 centeredUV = (fragUV - 0.5) * 2.0;

    float distanceFromCenter = length(centeredUV);

    float alpha = 1.0 - smoothstep(
        0.55,
        1.0,
        distanceFromCenter
    );

    if (alpha <= 0.001)
        discard;

    float twinkle = 0.80 + 0.20 * 
        sin(time * 2.2 + fragPhase);

    float brightness = fragBrightness * twinkle;

    finalColor = vec4(
        fragColor.rgb * brightness,
        alpha * brightness * fragColor.a
    );
}
