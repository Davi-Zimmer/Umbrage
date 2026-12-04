
#version 330

in vec3 vertexPosition;
in vec2 vertexTexCoord;
in vec4 vertexTangent;



uniform mat4 mvp;
uniform vec3 cameraPosition;
uniform vec3 cameraRight;
uniform vec3 cameraUp;
uniform vec3 direction;
uniform float nebulaDistance;
uniform float time;
out vec2 fragUV;

void main()
{
    float angle = time;

    vec2 rotated = vertexPosition.xy;

    vec3 center = cameraPosition + normalize( direction ) * (nebulaDistance / 10);
    
    
    vec3 forward = normalize(direction);

    vec3 referenceUp = vec3(0.0, 1.0, 0.0);

    vec3 right = normalize(cross(forward, referenceUp));
    vec3 up = normalize(cross(right, forward));

    float width = vertexTangent.x;
    float height = vertexTangent.y;

    vec3 worldPosition =
        center +
        right * rotated.x * width +
        up    * rotated.y * height;

    gl_Position = mvp * vec4(worldPosition, 1.0);

    fragUV = vertexTexCoord;
}
