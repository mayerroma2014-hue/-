shader_type sky;
render_mode use_debanding;

uniform vec3 sun_dir = vec3(.57,.68,.46);
uniform float dusk = 0.;

float hash(vec2 p) {
    vec3 k = fract(p.xyx * vec3(.1031,.1030,.0973));
    k += dot(k,k.yzx+33.33);
    return fract((k.x+k.y)*k.z);
}
float noise(vec2 p) {
    vec2 i=floor(p), f=fract(p);
    f=f*f*(3.-2.*f);
    return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y);
}
void sky() {
    float y = max(0., EYEDIR.y);
    float sun = max(dot(EYEDIR,sun_dir),0.);
    vec3 horizon = mix(vec3(.91,1.15,1.24),vec3(.82,.27,.12),dusk);
    vec3 zenith = mix(vec3(.028,.27,.75),vec3(.018,.04,.15),dusk);
    vec3 sky_color = mix(horizon,zenith,pow(min(y*1.18,1.),.265));
    vec2 p = EYEDIR.xz*4.5/(.29+y);
    float clouds = noise(p)*.57 + noise(p*2.2)*.25 + noise(p*5.5)*.13 + noise(p*12.)*.05;
    float cloud = smoothstep(.56,.71,clouds)*smoothstep(.015,.18,y);
    sky_color = mix(sky_color,mix(vec3(1.45,1.39,1.2),vec3(.43,.17,.18),dusk)*(.7+.35*clouds),cloud*.88);
    sky_color += vec3(1.,.68,.38)*(pow(sun,9.)*.34+pow(sun,180.)*.88+smoothstep(.99965,.99987,sun)*6.);
    sky_color += dusk*smoothstep(.996,1.,hash(floor(p*50.)))*smoothstep(.15,.65,y)*.64;
    COLOR=sky_color;
}
