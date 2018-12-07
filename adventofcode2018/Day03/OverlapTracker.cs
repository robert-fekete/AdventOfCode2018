using System;
using System.Collections.Generic;

namespace adventofcode2018.Day03
{
    internal class OverlapTracker
    {
        private readonly List<Area> areas = new List<Area>();
        private readonly HashSet<Point> overlap = new HashSet<Point>();

        public void AddArea(Area newArea)
        {
            foreach (var area in areas)
            {
                if (area.HasOverlap(newArea))
                {
                    var points = area.GetOverlap(newArea);
                    overlap.UnionWith(points);
                }
            }

            areas.Add(newArea);
        }

        public int Size => overlap.Count;
    }
}
