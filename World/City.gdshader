shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform float dusk = 0.;
uniform sampler2D contacts : filter_linear_mipmap, repeat_disable;
varying vec3 pos;
varying vec3 norm;

float hash(vec2 p) {
    vec3 a = fract(p.xyx * vec3(.1031,.1030,.0973));
    a += dot(a, a.yzx + 33.33);
    return fract((a.x + a.y) * a.z);
}
void vertex() {
    pos = (MODEL_MATRIX * vec4(VERTEX,1.)).xyz;
    norm = MODEL_NORMAL_MATRIX * NORMAL;
}

// Colour alpha encodes surface type. Stone joints fade into the base colour in the distance.
float blocks(vec2 p, float grout, float depth) {
    float fade = 1. - smoothstep(.08,.7,length(fwidth(p)));
    p.x += .5 * mod(floor(p.y),2.);
    vec2 k = abs(fract(p)-.5);
    float edge = max(k.x,k.y);
    float gap = smoothstep(.5-grout,.5,edge);
    float bevel = smoothstep(.48-grout,.5-grout,edge) * (1.-gap);
    return 1. + (.13*(hash(floor(p))-.5) - gap*depth + bevel*.045)*fade;
}
void fragment() {
    int type = int(round(COLOR.a*255.));
    vec3 paint = COLOR.rgb;
    vec2 wall = vec2(dot(pos.xz, vec2(norm.z,-norm.x)), pos.y);
    float grain = hash(floor((pos.xz + pos.y) * 95.))-.5;
    paint *= 1. + grain*.035;
    ROUGHNESS = .85;
    SPECULAR = .22;
    if (type == 1) {
        paint *= blocks(pos.xz*vec2(1.25,1.9), .032, .32);
    } else if (type == 2) {
        paint *= blocks(pos.xz*vec2(2.7,4.7), .07, .25);
    } else if (type == 3) {
        paint *= 1. + grain*.038 - .14*exp(-max(pos.y,0.));
    } else if (type == 4) {
        vec2 uv = vec2(wall.x*6.,pos.y*6.);
        paint *= blocks(uv,.09,.24) * (1. + .08*sin(uv.x*6.283));
    } else if (type == 5) {
        paint *= blocks(wall*vec2(1.35,2.7),.046,.25);
    } else if (type == 6) {
        paint *= 1.+grain*.19;
    } else if (type == 7 || type == 8) {
        float t = smoothstep(.65,3.4,mod(pos.y-.55,3.2));
        paint *= .74 + .52*t;
        paint += .055 * smoothstep(.92,.99, sin(6.*wall.x-3.*pos.y));
        ROUGHNESS = .28;
        SPECULAR = .52;
        EMISSION = mix(vec3(.012,.028,.038),vec3(1.7,.78,.22)*(.55+.45*t), dusk*float(type==8));
    } else if (type == 9) {
        EMISSION = vec3(1.,.56,.18)*(.9 + 4.*dusk);
    } else if (type == 10) {
        ROUGHNESS = .22;
        EMISSION = vec3(.035,.13,.14)*(1.+sin(TIME*2.+pos.x*12.+pos.z*5.)*.25);
    }
    if (pos.y < 1.0) {
        float contact = texture(contacts,pos.xz/220.+.5).r;
        paint *= 1. - (1.-smoothstep(.14,1.,pos.y))*contact*vec3(.37,.33,.28);
    }
    ALBEDO = OUTPUT_IS_SRGB ? paint : pow(max(paint, vec3(0.)),vec3(2.2));
}
