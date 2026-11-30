#version 330

in vec3 vertexPosition;
in vec2 vertexTexCoord;
in vec3 vertexNormal;
in vec4 vertexTangent;
in vec4 vertexColor;

uniform mat4 mvp;

uniform vec3 cameraPosition;
uniform vec3 cameraRight;
uniform vec3 cameraUp;

uniform float starRadius;

out vec2 fragUV;
out vec4 fragColor;
out float fragPhase;
out float fragBrightness;

void main()
{
    vec3 direction = normalize(vertexNormal);

    vec3 center = cameraPosition + direction * starRadius;

    vec3 worldPosition =
        center +
        cameraRight * vertexPosition.x * vertexTangent.x +
        cameraUp * vertexPosition.y * vertexTangent.x;

    gl_Position = mvp * vec4(worldPosition, 1.0);

    fragUV = vertexTexCoord;
    fragColor = vertexColor;

    // Metadados da estrela:
    // x = tamanho
    // y = fase da cintilação
    // z = brilho
    fragPhase = vertexTangent.y;
    fragBrightness = vertexTangent.z;
}
