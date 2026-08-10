using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Core
{
    /// <summary>Abstraction of complex hex-based operations that require access to HexStorage.</summary>
    /// <param name="storage"></param>
    public class HexOperations(IHexReadOnlyStorage storage)
    {
        /// <summary>Gets the nearest <see cref="Hex"/> or hexes on the layout to the coordinates specified.</summary>
        /// <param name="coords"></param>
        /// <param name="vars"></param>
        /// <returns></returns>
        public IReadOnlyList<Hex> GetNearestHexes(HexCoordinates coords, IHexReadOnlyVariables vars)
        {
            if (storage.HexCount == 0) return [];
            if (storage.HexCount == 1) return [storage.GetAllHexes().First().Value];
            List<List<HexCoordinates>> rings = [[coords]];
            HashSet<HexCoordinates> visited = [coords];
            int radius = 0;
            List<Hex> results = [];
            while (results.Count <= 0)
            {
                rings.Add([]);
                foreach (var hc in rings[radius])
                {
                    foreach (var direction in vars.DirectionIndex.Keys)
                    {
                        var neighbour = hc + direction;
                        if (visited.Contains(neighbour)) continue;
                        var hex = storage.GetHex(neighbour);
                        if (hex is not null) results.Add(hex);
                        rings[radius + 1].Add(neighbour);
                        visited.Add(neighbour);
                    }
                }
                radius++;
            }
            return results;
        }

        //Prereq's: start and end exist on the grid, and are connected.
        //TODO: Default maxSteps to a sensible value based on the position of start within the layout
        public IReadOnlyList<Hex> GetPath(Hex start, Hex end, IHexReadOnlyVariables vars, int maxSteps)
        {
            if (start == end) return [end];
            if (start.IsNeighbour(end)) return [start, end];

            //Get a 2d collection of all hexes that can be reached from start in maxSteps (BFS)
            List<List<Hex>> rings = [[start]];
            HashSet<HexCoordinates> visited = [start.Coordinates];
            for (int i = 0; i < maxSteps; i++)
            {
                rings.Add([]);
                foreach (var coords in rings[i])
                {
                    foreach (var direction in vars.DirectionIndex.Keys)
                    {
                        var neighbour = coords + direction;
                        if (visited.Contains(neighbour)) continue;

                        var hex = storage.GetHex(neighbour);
                        if (hex is not null) rings[i + 1].Add(hex);
                        visited.Add(neighbour);
                    }
                }
            }

            //Navigate through the collection to find the shortest path
            int j = 1;
            int storeJ = 0;
            List<Hex> journey = [start];
            visited = [start.Coordinates];
            while (j > 0)
            {
                //If last ring was explored with no progress, go back a hex
                if (j == storeJ || j > rings.Count) journey.Remove(journey[--j]);

                storeJ = j;
                var ring = rings[j];
                foreach (var hex in ring)
                {
                    //If not a neighbour or previously explored, go to next
                    if (!journey[j - 1].IsNeighbour(hex) || visited.Contains(hex.Coordinates)) continue;

                    //Otherwise, add to current journey
                    journey.Add(hex);
                    if (hex == end) return journey;
                    visited.Add(hex.Coordinates);
                    j++;

                    //End this loop and explore from here on
                    break;
                }
            }
            return journey;
        }
    }
}
