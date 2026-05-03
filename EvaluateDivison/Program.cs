using EvaluateDivison;

Console.WriteLine("Hello, World!");
//Input: equations = [["a","b"],["b","c"]], values = [2.0,3.0], queries = [["a","c"],["b","a"],["a","e"],["a","a"],["x","x"]]Input: equations = [["a","b"],["b","c"]], values = [2.0,3.0], queries = [["a","c"],["b","a"],["a","e"],["a","a"],["x","x"]]
EvalDivisionSolution solution = new EvalDivisionSolution();
solution.CalcEquation([["a", "c"], ["b", "e"], ["c", "d"], ["e", "d"]], [2.0, 3.0, 0.5, 5.0], [["a", "b"]]);