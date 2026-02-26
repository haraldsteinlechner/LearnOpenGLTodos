#version 330 core
out vec4 FragColor;

in vec3 ourColor;
in vec2 TexCoord;
in vec3 FragPos;
in vec3 Normal;

// texture sampler
uniform sampler2D texture1;

// lighting
uniform vec3 lightDir;
uniform vec3 lightColor;
uniform float ambientStrength;

void main()
{
	// TODO: calculate ambient lighting

	// TODO: calculate diffuse lighting

	// combine lighting with texture and vertex color
	vec3 texColor = texture(texture1, TexCoord).rgb;
	vec3 result = texColor * ourColor; // TODO: multiply by lighting
	FragColor = vec4(result, 1.0);
}
