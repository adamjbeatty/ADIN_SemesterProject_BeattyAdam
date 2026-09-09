using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.Mathematics;

namespace SampleScene
{
    public class AStar : MonoBehaviour
    {


        List<List<int>> testMap = new() 
        {
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0},
            new(){0,0,0,0,0,0,0,0,0,0}
        };



        


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        List<List<int>> FindPath(List<int> start, List<int> end)
        {

            List<List<int>> open = new() {};
            List<List<int>> closed = new() {start};

            if(start[0] > 0)
            {
                open.Add(new List<int> {start[0] - 1,start[1]});
            }
            if(start[1] > 0)
            {
                open.Add(new List<int> {start[0],start[1] - 1});
            }

            int estimatedDist = (math.abs(start[0] - end[0]) + math.abs(start[1] - end[1]));


            return null;
        }
    }
}