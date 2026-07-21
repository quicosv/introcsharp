int a = 5;
int b = 4;
int c = 2;
// Primero multiplicaciones y divisiones y luego sumas y restas
int d = a + b * c; // 13
Console.WriteLine(d);
// Primero se hace lo de dentro del paréntesis
d = (a + b) * c; // 18
Console.WriteLine(d);