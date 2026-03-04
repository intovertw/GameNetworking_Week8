using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class APIManager : MonoBehaviour
{
    public TMP_Text APIText, pageNumberText;
    public Button previousButton, nextButton;

    private string url;

    private int pageNumber;

    void Start()
    {
        //set all variables and load up first page as default
        pageNumber = 1;
        pageNumberText.text = pageNumber.ToString();
        APIText.text = "";
        url = "https://dogapi.dog/api/v2/breeds?page[number]=1&page[size]=10";
        StartCoroutine(GetData(url));

        //add listeners for buttons to change pages and functions to change pageNumber variable
        previousButton.onClick.AddListener(PreviousButton);
        nextButton.onClick.AddListener(NextButton);
    }

    //shows pageNumber variable for you in console
    void Update()
    {
        Debug.Log(pageNumber);
    }

    //simple pageNumber changes after buttons above are clicked
    void PreviousButton()
    {
        pageNumber--;

        if (pageNumber < 1)
        {
            pageNumber = 1;
            return;
        }

        ChangePage();
    }

    void NextButton()
    {
        pageNumber++;

        if (pageNumber > 29)
        {
            pageNumber = 29;
            return;
        }

        ChangePage();
    }

    //function to change pages, calls enumerator to get data for relevant page.
    //gets url and appends pageNumber to get appropriate page. 
    //also clears out APIText
    void ChangePage()
    {
        APIText.text = "";

        url = $"https://dogapi.dog/api/v2/breeds?page[number]={pageNumber.ToString()}&page[size]=10";

        pageNumberText.text = pageNumber.ToString();

        StartCoroutine(GetData(url));
    }

    //gets data from DogAPI and sets APIText to display into game
    IEnumerator GetData(string passedUrl)
    {
        //Debug.Log(passedUrl);

        using (UnityWebRequest request = UnityWebRequest.Get(passedUrl))
        {
            yield return request.SendWebRequest();

            //err check
            if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(request.error);
                Debug.Log("in error");
            }
            else
            {
                Debug.Log("in success");

                //parse DogAPI json
                string json = request.downloadHandler.text;
                SimpleJSON.JSONNode facts = SimpleJSON.JSONNode.Parse(json);

                //where the magic happens...
                //Debug.Log(facts["data"][0]["attributes"]["name"]);

                //sets APIText (very clunky)
                //if statement checks if male_weight variable is null, if so, dont put it in APIText (clunky clunk)
                for(int i = 0; i < 10; i++)
                {
                    if (facts["data"][i]["attributes"]["male_weight"]["max"] != null)
                    {
                        APIText.text += facts["data"][i]["attributes"]["name"] + "\n\n" + facts["data"][i]["attributes"]["description"] +

                        "\n\nMax Life: " + facts["data"][i]["attributes"]["life"]["max"].ToString() + " years" +
                        "\nMin Life: " + facts["data"][i]["attributes"]["life"]["min"].ToString() + " years" +

                        "\n\nMax Male Weight: " + facts["data"][i]["attributes"]["male_weight"]["max"].ToString() + " kg" +
                        "\nMin Male Weight: " + facts["data"][i]["attributes"]["male_weight"]["min"].ToString() + " kg" +

                        "\n\nMax Female Weight: " + facts["data"][i]["attributes"]["female_weight"]["max"].ToString() + " kg" +
                        "\nMin Female Weight: " + facts["data"][i]["attributes"]["female_weight"]["min"].ToString() + " kg" +

                        "\n\nHypoallergenic: " + facts["data"][i]["attributes"]["hypoallergenic"].ToString() + "\n\n\n\n";
                        ;
                    }
                    else break;
                }
            }
            //Debug.Log("in using");
        }
        //Debug.Log("in GetData()");
    }
}
