using System.Collections.Generic;
using UnityEngine;

public class RouteGeneration : MonoBehaviour
{
    //other componenets that are used
    LoopHandler loop;

    //finding components
    private void Start() {
        loop = GetComponent<LoopHandler>();
    }

    //this will return the direction that the map must be traversed
    bool FindDirectionOfSearchInSimulatedSpace(int start, int end) {
        if (start > end) {
            return true;
        }
        return false;
    }

    //the route generation algorithm
    public bool SimulatedSpace(int[] startingStars, float time) { 
        //creating lists
        loop.events = new List<float>();
        loop.eventSites = new List<int>();
        //bool to check if we are still searching
        bool simulationComplete = false;
        //bool to check if htere are still stars in range of the current star
        bool starsInRange;
        //temporary distance
        float tempDist = 0;
        //bools for speeding up the end of the search
        bool AttemptToSpeedUp = true;
        bool spedUp = false;
        //int for helping with speeding up the search
        int nextStar = startingStars[1];
        //bool to determine direction
        bool directionIsChanged = FindDirectionOfSearchInSimulatedSpace(startingStars[0], startingStars[1]);
        //float for setting the max travel distance
        float MaxTravelDistance = 10;
        //if the direction is not the normal direction, flip the order of the list
        if (directionIsChanged) {
            loop.orderedList.Reverse();
            startingStars[0] = loop.orderedList.Count - 1 - startingStars[0];
            startingStars[1] = loop.orderedList.Count - 1 - startingStars[1];
        }
        //ints to store the nodes being used
        int currentNode = startingStars[0];
        int nextNode = currentNode;
        //list of stars near the current star
        List<int> nearbyStars = new List<int>();
        //add the first node to the route
        loop.route.Add(loop.orderedList[currentNode]);
        //the pathfinding loop
        while (!simulationComplete) {
            //runs if the ship is not moving
            if (tempDist <= 0) {
                //run if current star is the end star
                if (currentNode == startingStars[1]) {
                    loop.events.Add(-1);
                    simulationComplete = true;
                }
                //runs when the current star is behind the end star
                else if (currentNode > startingStars[1] || spedUp) {
                    // is the current star traveling in the same direction as the end star
                    if (loop.stars[loop.orderedList[currentNode]].GetDirection() == loop.stars[loop.orderedList[startingStars[1]]].GetDirection() && AttemptToSpeedUp == true) {
                        //float to hold the distance between the current star and the final star
                        float boundary = Mathf.Abs(loop.stars[loop.orderedList[currentNode]].GetRadius() - loop.stars[loop.orderedList[startingStars[1]]].GetRadius());
                        //check the next 40 items and make sure that they are all not at war and within the list.
                        for (int i = 1; i <= 20; i++) {
                            if (currentNode + i < loop.orderedList.Count && loop.stars[loop.orderedList[currentNode + i]].GetAtWar() == 0) {
                                //only add stars moving the other direction.
                                if (loop.stars[loop.orderedList[currentNode]].GetDirection() != loop.stars[loop.orderedList[currentNode + i]].GetDirection()) {
                                    //add the star if it is close enough to go straight to the end star
                                    if (Mathf.Abs(loop.stars[loop.orderedList[currentNode]].GetRadius() - loop.stars[loop.orderedList[currentNode + i]].GetRadius()) + boundary < MaxTravelDistance - 1) {
                                        nextStar = currentNode + i;
                                        AttemptToSpeedUp = false;
                                        //the search has been sped up and now the final star is the only star we can travel to
                                        spedUp = true;
                                    }
                                }
                            }
                            //check to see if the stars are going in different directions and if they are at war
                            if (loop.stars[loop.orderedList[currentNode]].GetDirection() != loop.stars[loop.orderedList[currentNode - i]].GetDirection() && loop.stars[loop.orderedList[currentNode - i]].GetAtWar() == 0) {
                                //check to see if the star is close enough to go straight to the end
                                if (Mathf.Abs(loop.stars[loop.orderedList[currentNode]].GetRadius() - loop.stars[loop.orderedList[currentNode - i]].GetRadius()) < MaxTravelDistance - 1) {
                                    nextStar = currentNode - i;
                                    AttemptToSpeedUp = false;
                                    //the search has been sped up
                                    spedUp = true;
                                }
                            }
                        }
                        //if nothing is close enough then we cannot speed up the search
                        AttemptToSpeedUp = false;
                    }
                    //assume stars are in range
                    starsInRange = true;
                    float j = 0;
                    while (starsInRange) {
                        //is the star close enough after j seconds for us to travel to it in j seconds
                        if (Vector3.Distance(loop.stars[loop.orderedList[currentNode]].Move(time), loop.stars[loop.orderedList[nextStar]].Move(time + j)) < j) {
                            //if so, we have found the next star in the route and the next star must be set to the end
                            nextNode = nextStar;
                            if (nextStar != startingStars[1]) {
                                nextStar = startingStars[1];
                            }
                            //set the time of the lerp
                            tempDist = j;
                            starsInRange = false;
                        }
                        j += 0.5f;
                        //if the star doesnt get close enough, then stars are not in range.
                        if (j == MaxTravelDistance + 0.5f) {
                            starsInRange = false;
                        }
                    }
                }
                //used for finidng the next star in every other case
                else{
                    //assume that stars are in range and reset the list of nearby stars
                    starsInRange = true;
                    int i = 1;
                    nearbyStars.Clear();
                    //while we are assuming that stars are in range of the current star
                    while (starsInRange) {
                        //check the next star in the ordered list
                        if (currentNode + i < loop.orderedList.Count) {
                            //is it's radius within max distance of the current stars and is it not at war
                            if (Mathf.Abs(loop.stars[loop.orderedList[currentNode]].GetRadius() - loop.stars[loop.orderedList[currentNode + i]].GetRadius()) < MaxTravelDistance - 1 && currentNode + i <= startingStars[1] + 10 && loop.stars[loop.orderedList[currentNode + i]].GetAtWar() == 0) {
                                //if so, add it it nearcy stars
                                nearbyStars.Add(currentNode + i);
                            }
                            else {
                                //otherwise, our assumption that there are still stars in range is false
                                starsInRange = false;
                            }
                        }
                        //we are at the end of the list
                        else {
                            starsInRange = false;
                        }
                        i++;
                    }
                    //if there was one or more star in range, we can now do this
                    if (nearbyStars.Count != 0) {
                        //make sure that the furthest away stars are checked first because we want to travel as far as possible in each step
                        nearbyStars.Reverse();
                        for (i = 0; i < nearbyStars.Count; i++) {
                            //assume stars are in range
                            starsInRange = true;
                            float j = 0;
                            //while stars are in range
                            while (starsInRange) {
                                //check to see if the physical distance between the stars is less than the amount of time needed to reach the star at any given time within the next maximum distance frames
                                if (Vector3.Distance(loop.stars[loop.orderedList[currentNode]].Move(time), loop.stars[loop.orderedList[nearbyStars[i]]].Move(time + j)) < j) {
                                    //if they are then set the next node and stop searching
                                    nextNode = nearbyStars[i];
                                    tempDist = j;
                                    starsInRange = false;
                                    i += 50;
                                }
                                j += 0.5f;
                                //if j gets too high, then this star must not get close enough
                                if (j == MaxTravelDistance + 0.5f) {
                                    starsInRange = false;
                                }
                            }
                        }
                    }
                }
                //if the next node has been changed (we have found the next node to traverse)
                if (nextNode != currentNode) {
                    //add the next node to route and inout a traversal event into the event queue
                    loop.route.Add(loop.orderedList[nextNode]);
                    loop.events.Add(1);
                    loop.events.Add(tempDist);
                    loop.eventSites.Add(loop.orderedList[currentNode]);
                    loop.eventSites.Add(loop.orderedList[nextNode]);
                    //set the current star and temporarily stop searching
                    tempDist += 1;
                    currentNode = nextNode;
                }
            }
            //check all stars to see if any have started or ended wars and record an event if they have
            for (int i = 0; i < loop.orderedList.Count; i++) {
                int result = loop.stars[i].IsAtWar();
                if (result == 0) {
                    continue;
                }
                else if (result == 1) {
                    loop.events.Add(2);
                    loop.eventSites.Add(i);
                }
                else {
                    loop.events.Add(3);
                    loop.eventSites.Add(i);
                }
            }
            //record a time advance event
            loop.events.Add(0);
            loop.eventSites.Add(0);
            tempDist -= 1;
            time += 1;
            if (time >= 10000) {
                return false;
            }
        }
        //if the ordered list was changed, change it back
        if (directionIsChanged) {
            loop.orderedList.Reverse();
            startingStars[0] = loop.orderedList.Count - 1 - startingStars[0];
        }
        return true;
    }
}
