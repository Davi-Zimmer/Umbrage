
#version 330

in vec2 fragUV;
out vec4 finalColor;

uniform vec2 seed;
uniform vec2 shape;

uniform float scale;
uniform float warp;
uniform float threshold;

uniform vec3 colorA;
uniform vec3 colorB;
uniform vec3 colorC;

float hash(vec2 p)
{
    p += seed;

    return fract(
        sin(dot(p, vec2(127.1, 311.7))) * 43758.5453
    );
}

float noise(vec2 p)
{
    vec2 i = floor(p);
    vec2 f = fract(p);

    f = f * f * (3.0 - 2.0 * f);

    float a = hash(i);
    float b = hash(i + vec2(1, 0));
    float c = hash(i + vec2(0, 1));
    float d = hash(i + vec2(1, 1));

    return mix(
        mix(a, b, f.x),
        mix(c, d, f.x),
        f.y
    );
}

float fbm(vec2 p)
{
    float value = 0.0;
    float amplitude = 0.5;

    for (int i = 0; i < 6; i++)
    {
        value += noise(p) * amplitude;
        p *= 2.0;
        amplitude *= 0.5;
    }

    return value;
}

void main()
{
    vec2 uv = (fragUV - 0.5) * 2.0;

    // Formato e proporção da nebulosa.
    uv *= shape;

    // Distorção das nuvens.
    float n1 = fbm(uv * 3.0 * scale + seed);
    float n2 = fbm(uv * 4.0 * scale + seed + 17.3);

    vec2 distorted = uv +
        (vec2(n1, n2) - 0.5) * warp;

    // Massa principal.
    float cloud = fbm(distorted * 4.0 * scale + seed);

    // Densidade.
    float density = smoothstep(
        threshold,
        threshold + 0.35,
        cloud
    );

    // Bordas.
    float edge = 1.0 - smoothstep(
        0.65,
        1.0,
        length(uv)
    );

    density *= edge;

    // Cores.
    vec3 color = mix(
        colorA,
        colorB,
        smoothstep(0.35, 0.65, cloud)
    );

    color = mix(
        color,
        colorC,
        smoothstep(0.65, 0.9, cloud)
    );

    finalColor = vec4(color, density);
}
