using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text;

namespace EvaluateDivison
{
    internal class EvalDivisionSolution
    {
        public double[] CalcEquation(IList<IList<string>> equations, double[] values, IList<IList<string>> queries)
        {
            Dictionary<string, Dictionary<string, double>> graph = new Dictionary<string, Dictionary<string, double>>();
            Dictionary<string, HashSet<string>> relationGraph = new Dictionary<string, HashSet<string>>();
            


            for (int i = 0; i < equations.Count; i++) { 
                graph.TryAdd(equations[i][0], new Dictionary<string, double>());
                graph.TryAdd(equations[i][1], new Dictionary<string, double>());

                graph[equations[i][0]].Add(equations[i][1], values[i]);
                graph[equations[i][1]].Add(equations[i][0], 1 / values[i]);

                relationGraph.TryAdd(equations[i][0], new HashSet<string>());
                relationGraph.TryAdd(equations[i][1], new HashSet<string>());

                relationGraph[equations[i][0]].Add(equations[i][1]);
                relationGraph[equations[i][1]].Add(equations[i][0]);

                
            }
            //Built the graph, then find the relation between each char in equations, if they have relation, then add the relation to graph and relationGraph
            for (int i = 0; i < graph.Count; i++)
            {
                string key = graph.ElementAt(i).Key;
                for (int j = 0; j < graph.Count; j++) {
                    string compareKey = graph.ElementAt(j).Key;
                    if (graph[key].ContainsKey(compareKey))
                    {
                        continue;
                    }
                    else
                    {
                        if (relationGraph.ContainsKey(key) && relationGraph.ContainsKey(compareKey))
                        {
                            HashSet<string> relationSet = new HashSet<string>(relationGraph[key]);
                            relationSet.IntersectWith(relationGraph[compareKey]);
                            if (relationSet.Count > 0)
                            {
                                string relation = null;
                                foreach (var item in relationSet)
                                {
                                    relation = item;
                                    break;
                                }
                                graph.TryAdd(key, new Dictionary<string, double>());
                                graph.TryAdd(compareKey, new Dictionary<string, double>());
                                graph[key].TryAdd(compareKey, graph[key][relation] * graph[relation][compareKey]);
                                graph[compareKey].TryAdd(key, 1 / (graph[key][relation] * graph[relation][compareKey]));
                                relationGraph.TryAdd(key, new HashSet<string>());
                                relationGraph.TryAdd(compareKey, new HashSet<string>());
                                relationGraph[key].Add(compareKey);
                                relationGraph[compareKey].Add(key);
                            }
                        }
                    }
                
                }

            }

            List<double> result = new List<double>();

            for (int i = 0; i < queries.Count; i++)
            {
                if (graph.ContainsKey(queries[i][0]) && graph[queries[i][0]].ContainsKey(queries[i][1]))
                {
                    result.Add(graph[queries[i][0]][queries[i][1]]);
                    continue;
                }
                else
                {
                    // find a char that both queries[i][0] and queries[i][1] have relation with
                    if (relationGraph.ContainsKey(queries[i][0]) && relationGraph.ContainsKey(queries[i][1]))
                    {
                        HashSet<string> relationSet = new HashSet<string>(relationGraph[queries[i][0]]);
                        relationSet.IntersectWith(relationGraph[queries[i][1]]);
                        if (relationSet.Count > 0)
                        {
                            string relation = null;
                            foreach (var item in relationSet)
                            {
                                relation = item;
                                break;
                            }
                            result.Add(graph[queries[i][0]][relation] * graph[relation][queries[i][1]]);
                            //the new relations
                            graph.TryAdd(queries[i][0], new Dictionary<string, double>());
                            graph.TryAdd(queries[i][1], new Dictionary<string, double>());
                            graph[queries[i][0]].Add(queries[i][1], graph[queries[i][0]][relation] * graph[relation][queries[i][1]]);
                            graph[queries[i][1]].Add(queries[i][0], 1 / (graph[queries[i][0]][relation] * graph[relation][queries[i][1]]));

                            relationGraph.TryAdd(queries[i][0], new HashSet<string>());
                            relationGraph.TryAdd(queries[i][1], new HashSet<string>());
                            relationGraph[queries[i][0]].Add(queries[i][1]);
                            relationGraph[queries[i][1]].Add(queries[i][0]);
                        }
                        else
                        {
                            result.Add(-1);
                        }
                    }
                    else
                    {
                        result.Add(-1);
                    }
                }
            }

            return result.ToArray();

        }
    }
}
