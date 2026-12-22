//Я ПОПРОСИЛ НЕЙРОНКУ НАПИСАТЬ СМЕШНОЙ ШЕЙДЕР И ОН РЕАЛЬНО ОКАЗАЛСЯ СМЕШНЫМ ПОЭТОМУ Я ЕГО ТУТ ОСТАВЛЮ


shader_type spatial;
// Отключаем тест глубины (чтобы призрак светился сквозь стены, как требует лаба)
// и убираем лишние тени (unshaded), чтобы цвета были максимально сочными
render_mode depth_test_disabled, unshaded, cull_back;

uniform float rainbow_speed : hint_range(0.1, 10.0) = 2.5;
uniform float wobble_speed : hint_range(0.0, 15.0) = 5.0;
uniform float wobble_amount : hint_range(0.0, 0.5) = 0.08;
uniform float fresnel_power : hint_range(0.5, 5.0) = 2.0;

// Функция перевода из HSV в RGB для плавных радужных переливов
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void vertex() {
    // Смешное желейное колыхание вершин по синусоиде
    float wave = sin(VERTEX.y * 6.0 + TIME * wobble_speed) * cos(VERTEX.x * 6.0 + TIME * wobble_speed);
    VERTEX += NORMAL * wave * wobble_amount;
    
    // Лёгкое подпрыгивание вверх-вниз в воздухе
    VERTEX.y += sin(TIME * 3.0) * 0.1;
}

void fragment() {
    // Вычисляем край силуэта (эффект Френеля), чтобы контур светился ярче центра
    float fresnel = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), fresnel_power);
    
    // Переливаем оттенок по времени и по высоте объекта
    float hue = fract(TIME * rainbow_speed * 0.2 + UV.y * 0.8 + fresnel * 0.3);
    vec3 rainbow = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    // Делаем контур ярче и добавляем полоски сканирования
    float stripes = sin(UV.y * 40.0 - TIME * 8.0) * 0.15 + 0.85;
    
    ALBEDO = rainbow * stripes + vec3(fresnel * 0.4);
    // Полупрозрачность: центр чуть прозрачнее, края плотные и яркие
    ALPHA = clamp(0.45 + fresnel * 0.55, 0.0, 1.0);
}
