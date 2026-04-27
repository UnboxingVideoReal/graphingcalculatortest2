# boxMos_Graph
this is a graphing calculator a very simple one

## HOW DOES IT WORK?
it uses [Roslyn](https://github.com/dotnet/roslyn) to generate C# code according to a string and execute it. therefore, you must write C# snippets of code to generate functions.
it uses [Func](https://learn.microsoft.com/en-us/dotnet/api/system.func-2?view=net-10.0)s for creating lists of f(x) according to y.

with this Func, it generates a list with an x and a y from `x = -500` to `x = 500`. it then uses this list to plot points, and later connect them using trigonometry with vectors.

it can only support 1 function as of now.

## INSTRUCTIONS
however, you do not need to write "`x => {your function here}`". it can simply be "`{your function here}`" as i took the liberty of shortening the process for you (it was actually really easy)
you also do not need to write "`System.Math`" in its entirety. only `Math` will suffice. for example, "`System.Math.Pow(x, 2)`" becomes "`Math.Pow(x, 2)`"

also, use left, right, up and down arrow keys to pan the camera. note that the graph only extends so far.
write "`zoom={float}`" to change the zoom of the camera and look at graphs more closely

here are a list of common shortcuts if you dont know C# math:
see more here: https://learn.microsoft.com/en-us/dotnet/api/system.math?view=net-10.0

* Math.Sin(base)
* Math.Cos(base)
* Math.Tan(base)
* Math.Asin(base)
* Math.Acos(base)
* Math.Atan(base)
* Math.Pow(base, power)
* Math.Sqrt(base)
* Math.Root(base, power)
* Math.Abs(base)
* Math.Round(base)
* Math.Floor(base)
* Math.Log(base, power) - log
* Math.Log10(base) - log10
* Math.Log(base) - ln

constants:
* Math.PI - pi
* Math.E - natural log base constant
* Math.Tau - radians in one turn
