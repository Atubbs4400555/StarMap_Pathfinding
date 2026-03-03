using JetBrains.Annotations;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class StarSpawner : MonoBehaviour {
    //the slider that decides how many stars are generated
    [SerializeField]
    Slider numberslider;
    int numOfStars;

    //the prefab that we are generating
    [SerializeField]
    GameObject Prefab;

    //the other component that some variables are pulled from
    LoopHandler loop;

    //finding the other component 
    private void Start() {
        loop = gameObject.GetComponent<LoopHandler>();
    }

    //the generate star function
    public bool GenerateStars() {
        numOfStars = (int)numberslider.value;
        //find file and make path
        string fliepath = Path.Combine(Application.streamingAssetsPath, "Names.txt");
        //read lines of file
        string[] lines = File.ReadAllLines(fliepath);
        //destroy any exisiting stars
        if (loop.Stars != null) {
            for (int i = 0; i < loop.Stars.Count; i++) {
                Destroy(loop.Stars[i]);
            }
        }
        //create lists for the stars
        loop.stars = new List<Star>();
        loop.Stars = new List<GameObject>();
        bool incompleteCheck;
        int checkIncrementer;
        //add a star to the list, then run the creation script on the star
        for (int i = 0; i < numOfStars; i++) {
            loop.stars.Add(new Star());
            loop.stars[i].Creation(lines[i]);
            //check to see if the star has been created in the same radius as another star, if it has, change the radius and check again
            incompleteCheck = true;
            checkIncrementer = 0;
            while(incompleteCheck) {
                //if two stars have the same radius, generate a new radius for the new one
                if (Duplicate(checkIncrementer, i)) {
                    checkIncrementer = 0;
                    loop.stars[i].GenRad();
                }
                //check next star in the list
                else {
                    checkIncrementer++;
                }
                //the entire list has been checked
                if (checkIncrementer == loop.stars.Count - 1) {
                    incompleteCheck = false;
                }
            }
            //instatiate the prefab and then add it to the Stars list
            loop.Stars.Add(Instantiate(Prefab, loop.stars[i].Move(0), new Quaternion(0,0,0,0)));
            //set the name and colour of the new star
            loop.Stars[i].GetComponent<MeshRenderer>().material.color = Color.HSVToRGB(Random.Range(0f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.75f, 1f));
            loop.Stars[i].name = loop.stars[i].GetName();
        }
        //create an ordered version of the stars list called ordered list.
        OrderStars();
        return true;
    }

    //this performs an insertion sort to sort the stars by their radius size
    void OrderStars() {
        loop.orderedList = new List<int>();
        int holdvalue;
        for (int i = 0; i < loop.stars.Count; i++) {
            //add new element to list
            loop.orderedList.Add(i);
            for (int j = 0; j < loop.orderedList.Count - 1; j++) {
                //if the stars are in the wrong places swap them unitl they are all in the right place
                if (loop.stars[loop.orderedList[j]].GetRadius() > loop.stars[loop.orderedList[i]].GetRadius()) {
                    holdvalue = loop.orderedList[j];
                    loop.orderedList[j] = loop.orderedList[i];
                    loop.orderedList[i] = holdvalue;
                }
            }
        }
    }

    //this will check to see if two stars will spawn too close together based on their radius
    bool Duplicate(int j, int i) {
        //get radius of both stars
        float iradius = loop.stars[i].GetRadius();
        float jradius = loop.stars[j].GetRadius();
        //check to see if the stars are too close together (smaller radius sizes, bigger check radius)
        if (iradius > jradius - 7.5f / iradius && iradius < jradius + 7.5f / iradius) {
            return true;
        }
        return false;
    }
}


