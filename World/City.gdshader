shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform float dusk = 0.;
uniform float contact_span;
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
    norm = normalize(MODEL_NORMAL_MATRIX * NORMAL);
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
float noise2(vec2 p) {
    vec2 i = floor(p), t = smoothstep(vec2(0.),vec2(1.),fract(p));
    return mix(mix(hash(i),hash(i+vec2(1,0)),t.x),mix(hash(i+vec2(0,1)),hash(i+1.),t.x),t.y);
}

vec3 glazing(vec3 ray, vec3 n, float room, float h) {
    vec3 r = reflect(ray,n);
    float x = dot(r.xz,vec2(n.z,-n.x)) * 8.;
    float skyline = hash(vec2(floor(x),0.)) * .29 - .08;
    float sky = smoothstep(skyline,skyline+.05,r.y);
    float edge = pow(1.-abs(dot(ray,n)),3.);
    vec3 blue = mix(vec3(.17,.205,.215),vec3(.42,.53,.6),sky);
    blue *= .58 + room*.34 + h*.29 + edge*.53;
    return mix(blue, vec3(.15,.17,.21), dusk*.76);
}

void fragment() {
    int type = int(round(COLOR.a*255.));
    vec3 paint = COLOR.rgb;
    vec2 wall = vec2(dot(pos.xz, vec2(norm.z,-norm.x)), pos.y);
    vec2 surface = abs(norm.y) > .7 ? pos.xz : wall;
    vec3 ray = normalize(pos - CAMERA_POSITION_WORLD);
    float grain = hash(floor(surface * 95.))-.5;
    float age = noise2(surface*1.72)*.47 + noise2(surface*.32)*.53;
    paint *= .88 + age*.21 + grain*.054;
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
        paint = mix(paint,glazing(ray,norm,.6,t),.77);
        paint *= .75 + .46*t;
        ROUGHNESS = .28;
        SPECULAR = .52;
        EMISSION = mix(vec3(.012,.028,.038),vec3(1.7,.78,.22)*(.55+.45*t), dusk*float(type==8));
    } else if (type == 9) {
        EMISSION = vec3(1.,.56,.18)*(.9 + 4.*dusk);
    } else if (type == 10) {
        ROUGHNESS = .22;
        EMISSION = vec3(.035,.13,.14)*(1.+sin(TIME*2.+pos.x*12.+pos.z*5.)*.25);
    } else if (type >= 11 && type <= 15) {
        vec2 cell = fract(UV);
        vec2 offset = abs(cell-.5);
        vec2 px = max(fwidth(UV),vec2(.001));
        float room = hash(floor(UV)+round(COLOR.rb*255.)+round(norm.xz*dot(pos,norm)));
        bool shop = type == 15, glass = type >= 14;
        vec2 opening = glass ? vec2(.479, shop ? .457 : .387) : vec2(type==13 ? .333 : .217,.322);
        vec2 envelope = offset - opening;
        float boundary = max(envelope.x,envelope.y);
        float aa = clamp(max(px.x,px.y)*.64,.001,.13);
        float window = 1.-smoothstep(-aa,aa,boundary);
        if (!glass) {
            if (type == 12) paint *= blocks(wall*vec2(3.8,11.), .085, .39);
            if (type == 13) paint *= blocks(wall*vec2(.84,1.58),.042,.23);
            paint *= .89 + .21*age - .1*noise2(wall*vec2(8.,.81));
            if (type == 11 && abs(cell.x-.5) < .42 && offset.y < .33) {
                float slats = smoothstep(.2,.34,fract(UV.y*31.));
                paint = vec3(.18,.25,.229) * (.78+.24*slats);
            }
            float trim = 1.-smoothstep(.032-aa,.032+aa,boundary);
            paint = mix(paint,vec3(.78,.745,.65),trim);
            float lintel = max(offset.x-opening.x-.056,abs(cell.y-.143)-.029);
            paint = mix(paint,vec3(.7,.66,.575),1.-smoothstep(-aa,aa,lintel));
            paint *= 1. - .22*(1.-smoothstep(.04,.09,boundary))*step(.03,boundary);
        }
        float reflection = smoothstep(.2,.7,cell.y);
        vec3 pane = glazing(ray,norm,room,reflection);
        vec2 slope = vec2(dot(ray.xz,vec2(norm.z,-norm.x)),ray.y)/max(.24,abs(dot(ray,norm)));
        vec2 interior_uv = cell + slope * (glass ? .63 : .21);
        if (type==14) {
            float light = smoothstep(.18,.92,reflection);
            pane = mix(pane,paint,.42);
            pane += vec3(.15,.19,.21)*light*(1.-dusk);
            pane *= 1.-.21*step(.93,fract(interior_uv.x*2.));
        } else if (!shop) {
            float fabric = smoothstep(.065+.105*room,.098+.105*room,abs(interior_uv.x-.5));
            float pleat = .81+.16*cos(interior_uv.x*93.);
            pane = mix(pane,vec3(.82,.735,.62)*pleat,.43*fabric*step(.28,room));
            pane *= .82+.18*smoothstep(.05,.4,interior_uv.y);
        }
        float bars = min(abs(cell.x-.5),abs(cell.y-.615));
        if (glass) bars = min(abs(cell.x-.5),abs(cell.y-.735));
        float frame = (1.-smoothstep(.007-aa,.012+aa,bars)) * (1.-smoothstep(.025,.085,aa));
        float recess = smoothstep(-.067,-.012,boundary);
        float blinds = step(room,.37)*step(.76-room*.91,cell.y);
        pane = mix(pane,vec3(.45,.425,.38)*(.84+.13*sin(cell.y*96.)),blinds*.66);
        float inside = 1.;
        if (shop) {
            vec2 back = wall + .48*vec2(dot(ray.xz,vec2(norm.z,-norm.x)),ray.y)/max(.34,abs(dot(ray,norm)));
            vec2 rack = vec2(back.x*4.7,back.y*2.3);
            float books = hash(floor(rack));
            float display = step(.34,back.y)*step(back.y,2.19)*step(.44,noise2(vec2(floor(back.x*.58),1.)));
            float shelf = step(fract(rack.y),.082);
            float product = step(fract(rack.y),.3+.6*books)*step(fract(rack.x),.89);
            vec3 interior = mix(vec3(.12,.098,.071),vec3(.54,.35,.18),smoothstep(.33,3.4,back.y));
            interior = mix(interior,vec3(.27+.39*books,.26,.23)*product+vec3(.17,.16,.11)*shelf,display);
            pane = mix(pane,interior,.49);
            inside = mix(.29+.59*reflection, .08+books*.31, display);
        }
        pane *= 1.-.46*recess;
        pane = mix(pane,glass ? vec3(.16,.186,.19) : vec3(.56,.524,.47),frame);
        paint = mix(paint,pane,window);
        ROUGHNESS = mix(.88,.23,window);
        SPECULAR = .21+.28*window;
        float lights = shop ? .94 : smoothstep(.47,.5,room);
        EMISSION = vec3(1.,.41+.23*room,.14+.14*room)*lights*window*(1.-frame)*(1.-recess)*(.14+room*.78)*dusk*inside*(1.-.56*blinds);
    } else if (type == 16) {
        paint *= .69 + .57*noise2(surface*16.) + grain*.3;
        BACKLIGHT = paint*.19;
    } else if (type == 17) {
        paint *= .81 + age*.38 + grain*.21;
        paint *= 1.-.22*smoothstep(.6,.8,noise2(pos.xz*vec2(.18,1.5)));
        ROUGHNESS = .77 + grain*.21;
    } else if (type == 18) {
        vec2 p = vec2(pos.x + pos.z, pos.z - pos.x) * vec2(1.78, 3.45);
        paint *= blocks(p + .075*age, .087, .45) * (.83 + .31*age + grain*.135);
        ROUGHNESS = .69 + age*.21;
    } else if (type == 19) {
        vec2 p = pos.xz * .86;
        vec2 motif = abs(fract(p)-.5);
        float inlay = 1.-smoothstep(.025,.046,abs(motif.x+motif.y-.37));
        paint = mix(paint,vec3(.43,.32,.25),inlay*.73);
        paint *= blocks(p*8.,.08,.31);
    }
    if (pos.y < 1.0) {
        float contact = texture(contacts,pos.xz/contact_span+.5).r;
        paint *= 1. - (1.-smoothstep(.14,1.,pos.y))*contact*vec3(.37,.33,.28);
    }
    ALBEDO = OUTPUT_IS_SRGB ? paint : pow(max(paint, vec3(0.)),vec3(2.2));
}
