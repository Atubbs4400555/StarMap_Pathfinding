using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LoopHandler : MonoBehaviour
{

    //lists of stars
    [HideInInspector]
    public List<Star> stars;
    [HideInInspector]
    public List<GameObject> Stars;
    //lists of pointers to items in the above lists
    [HideInInspector]
    public List<int> orderedList;
    [HideInInspector]
    public List<int> route = new List<int>();
    [HideInInspector]
    public List<int> eventSites;
    //queue of events
    [HideInInspector]
    public List<float> events;

    //types of timestep
    int currentEvent;
    int time = 0;
    int elapsedTime;

    //inputs
    [SerializeField]
    InputActionReference pause;
    [SerializeField]
    InputActionReference startSelection;
    [SerializeField]
    InputActionReference endSelection;
    [SerializeField]
    InputActionReference generateStars;
    [SerializeField]
    InputActionReference generateRoute;
    [SerializeField]
    InputActionReference exit;

    //array to check if buttons are active
    bool[] button = new bool[5] { true, true, true, true, true };

    //bools for deciding when to advance time
    bool paused = true;
    bool GenerationComplete;

    //other components that are used
    StarSpawner starSpawner;
    RouteGeneration routeGeneration;
    ShipMovement shipMovement;
    LineRenderer pathRend;
    //ui elements
    TextMeshProUGUI TMProRouteDisp;

    //the start and end of the route
    int[] startingStars = new int[2] { -1, -1};

    //controls ship movement
    bool lerping;
    int startOfLerpTime;
    int currentStar;

    //finding other scripts that are used
    private void Start() {
        starSpawner = gameObject.GetComponent<StarSpawner>();
        routeGeneration = gameObject.GetComponent<RouteGeneration>();
        shipMovement = transform.GetChild(0).gameObject.GetComponent<ShipMovement>();
        TMProRouteDisp = GameObject.Find("RouteTextDisplay").GetComponent<TextMeshProUGUI>();
        pathRend = GameObject.Find("PathRenderer").GetComponent<LineRenderer>();
    }

    //the loop of operations
    void FixedUpdate() {
        //exit app
        if (exit.action.ReadValue<float>() == 1) {
            Application.Quit();
        }
        //pause / un-pause sim
        if (pause.action.ReadValue<float>() == 1 && button[0]) {
            StartCoroutine(ButtonBuffer(0));
            PauseButton();
        }
        //when not paused, simulate time
        if (GenerationComplete && !paused) {
            //is there a route to follow?
            if (route.Count == 0) {
                AdvanceTime();
            }
            else {
                EventQueue();
                currentEvent += 1;
            }
        }

        if (paused) {
            //select the first star
            if (startSelection.action.ReadValue<float>() == 1 && button[1]) {
                StartCoroutine(ButtonBuffer(1));
                StartCoroutine(ButtonBuffer(2));
                StartingPlanetSelected(0);
            }
            //select the last star
            else if (endSelection.action.ReadValue<float>() == 1 && button[2]) {
                StartCoroutine(ButtonBuffer(2));
                StartCoroutine(ButtonBuffer(1));
                StartingPlanetSelected(1);
            }
            //generate the stars
            else if (generateStars.action.ReadValue<float>() == 1 && button[3]) {
                StartCoroutine(ButtonBuffer(3));
                GenerationComplete = starSpawner.GenerateStars();
                startingStars = new int[2] { -1, -1 };
            }
            //find a route
            else if (generateRoute.action.ReadValue<float>() == 1 && button[4] && startingStars[0] != -1 && startingStars[1] != -1) {
                StartCoroutine(ButtonBuffer(4));
                //run the route generation script
                bool routeFound = routeGeneration.SimulatedSpace(startingStars, time);
                //reset the text box and check to see if a route was found
                TMProRouteDisp.text = "";
                if (!routeFound) {
                    TMProRouteDisp.text = "Route Generation Impossible";
                    route.Clear();
                }
                //display the route to the player
                pathRend.positionCount = route.Count;
                for (int i = 0; i < route.Count; i++) {
                    Stars[route[i]].GetComponent<MeshRenderer>().material.color = new Color(255, 255, 255);
                    TMProRouteDisp.text += stars[route[i]].GetName() + "\n";
                    pathRend.SetPosition(i, Stars[route[i]].transform.position);
                }
                //set the event queue to the begining
                currentEvent = 0;
                currentStar = orderedList[startingStars[0]];
                elapsedTime = 0;
            }
        }
    }

    //if it is paused, un-pause it. visa versa.
    void PauseButton() {
        if (paused) {
            paused = false;
        }
        else {
            paused = true;
        }
    }

    //once a button is pressed, disable it to avoid double presses.
    IEnumerator ButtonBuffer(int input) {
        button[input] = false;
        yield return new WaitForSecondsRealtime(0.5f);
        button[input] = true;
    }

    //selecting the start and end stars
    void StartingPlanetSelected(int startEnd) {
        //reset existing selected stars and/or existing route
        if (startingStars[startEnd] != -1) {
            Stars[orderedList[startingStars[startEnd]]].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
        }
        if (route.Count != 0) {
            for (int i = 0; i < route.Count; i++) {
                Stars[route[i]].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
            }
            route.Clear();
        }
        //find the position of the mouse and select the star that is pointed to
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit)) {
            if (hit.transform != null) {
                startingStars[startEnd] = Stars.IndexOf(hit.transform.gameObject);
                Stars[startingStars[startEnd]].GetComponent<MeshRenderer>().material.color = Color.white;
                //convert the starting star to be an index of the ordered list for help with pathfinding
                startingStars[startEnd] =  orderedList.IndexOf(startingStars[startEnd]);
                //display text to show the new route
                if (startingStars[0] != -1 && startingStars[1] != -1) {
                    TMProRouteDisp.text = "starting star: " + stars[orderedList[startingStars[0]]].GetName() + "\n" + "ending star: " + stars[orderedList[startingStars[1]]].GetName();
                }
                else {
                    if (startEnd == 0) {
                        TMProRouteDisp.text = "starting star: " + stars[orderedList[startingStars[0]]].GetName() + "\n" + "ending star: ";
                    }
                    else {
                        TMProRouteDisp.text = "starting star: " + "\n" + "ending star: " + stars[orderedList[startingStars[1]]].GetName();
                    }
                }
            }
        }
    }

    //move the stars and ship through time
    void AdvanceTime() {
        //change position of all stars
        for (int i = 0; i < Stars.Count; i++) {
            Stars[i].transform.position = stars[i].Move(time);
        }
        //change the position of the path renderer
        pathRend.positionCount = route.Count;
        for (int i = 0; i < route.Count; i++) {
            pathRend.SetPosition(i, Stars[route[i]].transform.position);
        }
        //lerp the ship if it is moving
        if (lerping) {
            lerping = shipMovement.Lerp(stars[eventSites[startOfLerpTime]].Move(time), stars[eventSites[startOfLerpTime + 1]].Move(time + events[startOfLerpTime + 1]), events[startOfLerpTime + 1]);
            if (!lerping) {
                Stars[currentStar].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
                shipMovement.move(stars[currentStar].Move(time));
            }
        }
        // move the ship with the current star if not moving
        else {
            shipMovement.move(stars[currentStar].Move(time));
        }
        time += 1;
    }

    //stepping through the event queue
    void EventQueue() {
        //assign the event being checked
        float nextEvent = events[currentEvent];
        //a 0 event means that time needs to be advanced, this is the most common event
        if (nextEvent == 0) {
            AdvanceTime();
            elapsedTime += 1;
        }
        //a 1 event means that the ship needs to start moving to the next planet
        else if (nextEvent == 1) {
            //set the ship to lerp during the advancing of time
            lerping = true;
            //find the necessary info for the lerp and remove the old star from the route
            Stars[eventSites[currentEvent]].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
            startOfLerpTime = currentEvent;
            route.Remove(currentStar);
            //set the new current star
            currentStar = eventSites[currentEvent + 1];
            //skip the next event in the queue as a 1 evetn will always be followed by a time for the lerp rather than a new event
            currentEvent += 1;
        }
        //a 2 event means that a war has started somewhere
        else if (nextEvent == 2) {
            //change the waring star's colour
            Stars[eventSites[currentEvent]].GetComponent<MeshRenderer>().material.color = Color.red;
            Debug.Log(stars[eventSites[currentEvent]].GetName() + " Is At War for " + stars[eventSites[currentEvent]].GetRecordedWar() + " Months");
        }
        //a 3 event means that a war has ended somwhere
        else if (nextEvent == 3) {
            //reset the star's colour back to normal
            Stars[eventSites[currentEvent]].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
            Debug.Log("The war in " + stars[eventSites[currentEvent]].GetName() + " is over");
        }
        //a -1 event means that the queue is over and the simulation needs to be stopped
        else if (nextEvent == -1) {
            route.Clear();
            TMProRouteDisp.text = "Route Completed In " + elapsedTime + " Months";
            paused = true;
        }
    }
}
