// Runs the graph several times per pixel and returns the average, which smooths edges inside the surface: steps, stripes,
// noise. MSAA cannot do that, because it only smooths the outline of the mesh.
//
// Why this is a template and not an HLSL file: the structures Varyings and SurfaceDescription only have the fields that the
// graph uses, so code that touches all of them needs the line conditions of a template.

#define SUPERSAMPLING_COUNT $splice(SampleCount)
static const float2 k_SampleOffsets[SUPERSAMPLING_COUNT] = { $splice(SampleOffsets) };

// What the rasterizer would have passed to a point that is offset by a fraction of a pixel.
// Custom interpolators are not moved.
Varyings OffsetVaryings(Varyings input, float2 offset)
{
    Varyings output = input;
    output.positionCS.xy += offset;
    $Varyings.positionWS:     output.positionWS += offset.x * ddx(input.positionWS) + offset.y * ddy(input.positionWS);
    $Varyings.normalWS:       output.normalWS += offset.x * ddx(input.normalWS) + offset.y * ddy(input.normalWS);
    $Varyings.tangentWS:      output.tangentWS += offset.x * ddx(input.tangentWS) + offset.y * ddy(input.tangentWS);
    $Varyings.texCoord0:      output.texCoord0 += offset.x * ddx(input.texCoord0) + offset.y * ddy(input.texCoord0);
    $Varyings.texCoord1:      output.texCoord1 += offset.x * ddx(input.texCoord1) + offset.y * ddy(input.texCoord1);
    $Varyings.texCoord2:      output.texCoord2 += offset.x * ddx(input.texCoord2) + offset.y * ddy(input.texCoord2);
    $Varyings.texCoord3:      output.texCoord3 += offset.x * ddx(input.texCoord3) + offset.y * ddy(input.texCoord3);
    $Varyings.texCoord4:      output.texCoord4 += offset.x * ddx(input.texCoord4) + offset.y * ddy(input.texCoord4);
    $Varyings.texCoord5:      output.texCoord5 += offset.x * ddx(input.texCoord5) + offset.y * ddy(input.texCoord5);
    $Varyings.texCoord6:      output.texCoord6 += offset.x * ddx(input.texCoord6) + offset.y * ddy(input.texCoord6);
    $Varyings.texCoord7:      output.texCoord7 += offset.x * ddx(input.texCoord7) + offset.y * ddy(input.texCoord7);
    $Varyings.color:          output.color += offset.x * ddx(input.color) + offset.y * ddy(input.color);
    $Varyings.screenPosition: output.screenPosition += offset.x * ddx(input.screenPosition) + offset.y * ddy(input.screenPosition);
    return output;
}

SurfaceDescription BuildSupersampledSurfaceDescription(Varyings input)
{
    SurfaceDescription sum = (SurfaceDescription)0;
    [unroll] for (int i = 0; i < SUPERSAMPLING_COUNT; i++)
    {
        SurfaceDescription surface = SurfaceDescriptionFunction(BuildSurfaceDescriptionInputs(OffsetVaryings(input, k_SampleOffsets[i])));
        $SurfaceDescription.BaseColor:          sum.BaseColor += surface.BaseColor / SUPERSAMPLING_COUNT;
        $SurfaceDescription.Alpha:              sum.Alpha += surface.Alpha / SUPERSAMPLING_COUNT;
        $SurfaceDescription.AlphaClipThreshold: sum.AlphaClipThreshold += surface.AlphaClipThreshold / SUPERSAMPLING_COUNT;
    }
    return sum;
}
