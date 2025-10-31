using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void LoadTrashGame()
    {
        SceneManager.LoadScene("TrashSortingGame");
    }

    public void LoadGardeningGame()
    {
        SceneManager.LoadScene("GardeningGame");
    }

    public void LoadCityBuilderGame()
    {
        SceneManager.LoadScene("CityBuilderGame");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
