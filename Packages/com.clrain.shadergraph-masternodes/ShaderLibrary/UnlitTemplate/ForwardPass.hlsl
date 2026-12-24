// The forward pass of Unlit + Custom Template. It is the one of URP, except that the graph runs through the function that
// Supersampling.template.hlsl adds to the shader.
#define BuildSurfaceDescription BuildSupersampledSurfaceDescription
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/UnlitPass.hlsl"
#undef BuildSurfaceDescription
