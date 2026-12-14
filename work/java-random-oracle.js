var Random = Java.type('java.util.Random');
for each (var seed in [1, 1234, 99]) {
    var rng = new Random(seed);
    var values = [];
    for (var i = 0; i < 12; i++) {
        var n = rng.nextInt();
        if (n < 0) n = -n;
        values.push(n % 100);
    }
    print(seed + ': ' + values.join(','));
}
