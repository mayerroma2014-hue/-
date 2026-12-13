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
    vec2 p = vec2(abs(world.x), world.z);
    edge = min(edge, length(max(vec2(95.-p.x, p.y-85.),vec2(0.))));
    edge = min(edge, length(max(vec2(250.-p.x, p.y-(world.x<0.?175.:235.)),vec2(0.))));
    edge = min(edge, max(0.,p.y+85.));
    if(p.x>420. || p.y < -438.) edge = max(edge, max(p.x-420., -438.-p.y));
    vec2 warp = vec2(sin(world.z*.44+TIME*.28),cos(world.x*.81+world.z*.62+TIME*.31));
    float a = waves(world.xz+.52*warp,TIME*1.2);
    float b = waves(world.zx*1.5+.75*warp,TIME*.9);
    vec3 n = normalize(vec3(a*.17,1.,b*.21));
    float spec = max(dot(reflect(-ray,n),sun_dir),0.);
    float fresnel = pow(1.-max(dot(ray,n),0.),4.);
    vec3 sea = mix(vec3(.036,.24,.245),vec3(.018,.102,.165),smoothstep(2.,26.,edge+a*2.));
    float ripple = waves(world.xz*vec2(1.6,4.6)+warp,TIME*1.75);
    sea *= (1. + a*.25 + b*.17 + ripple*.1)*(1.-.82*dusk);
    float glints = smoothstep(.55,.91,a*.48 + ripple*.61 + b*.23);
    sea += vec3(.43,.64,.62)*glints*(1.-dusk*.83);
    sea += fresnel*mix(vec3(.21,.34,.38),vec3(.22,.07,.12),dusk);
    sea += vec3(1.,.72,.39)*(pow(spec,110.)*1.7 + pow(spec,500.)*3.);
    float surf = 1. - smoothstep(.15,1.1,edge+a*.52+.32*sin(TIME+world.x*.7+world.z*.52));
    sea *= .67 + .33*smoothstep(0.,7.,edge);
    ALBEDO = sea + (1.-dusk*.72)*(surf*.21 + smoothstep(.78,.97,a)*.14);
}
