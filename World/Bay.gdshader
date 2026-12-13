shader_type spatial;
render_mode unshaded;
uniform float dusk = 0.;
uniform vec3 sun_dir;
varying vec3 world;

float waves(vec2 p, float t) {
    return .52*sin(p.x*1.7+p.y*2.1+t)+.24*sin(p.y*4.6+t*1.47-p.x*2.)+.16*sin(p.x*9.+p.y*5.8-t)+.08*cos(p.y*14.-p.x*7.+t*2.);
}
void vertex() {
    VERTEX.y += waves(VERTEX.xz*.4,TIME)*.105;
    world = (MODEL_MATRIX * vec4(VERTEX,1.)).xyz;
}
void fragment() {
    vec3 ray = normalize(CAMERA_POSITION_WORLD - world);
    float edge = length(max(abs(world.xz)-vec2(71.,65.),vec2(0.)));
    float a = waves(world.xz,TIME*1.2);
    float b = waves(world.zx*1.5,TIME*.9);
    vec3 n = normalize(vec3(a*.19,1.,b*.24));
    float spec = max(dot(reflect(-ray,n),sun_dir),0.);
    float fresnel = pow(1.-max(dot(ray,n),0.),4.);
    vec3 sea = mix(vec3(.027,.55,.48),vec3(.015,.245,.36),smoothstep(2.,26.,edge+a*2.));
    sea *= (1. + a*.18 + b*.11)*(1.-.82*dusk);
    sea += fresnel*mix(vec3(.21,.34,.38),vec3(.22,.07,.12),dusk);
    sea += vec3(1.,.72,.39)*(pow(spec,110.)*1.7 + pow(spec,500.)*3.);
    float surf = 1. - smoothstep(.15,1.1,edge+a*.52+.32*sin(TIME+world.x*.7+world.z*.52));
    ALBEDO = sea + (1.-dusk*.72)*(surf*.54 + smoothstep(.75,.95,a)*.25);
}
