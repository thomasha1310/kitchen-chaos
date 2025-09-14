using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour {

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSucceeded;
    public event EventHandler OnRecipeFailed;

    public static DeliveryManager Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;

    private List<RecipeSO> waitingRecipeSOList;

    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipesMax = 4;
    private int successfulRecipesCount = 0;

    private void Awake() {
        Instance = this;
        waitingRecipeSOList = new List<RecipeSO>();
    }

    private void Update() {
        spawnRecipeTimer += Time.deltaTime;
        if (spawnRecipeTimer > spawnRecipeTimerMax) {
            spawnRecipeTimer = 0;
            if (waitingRecipeSOList.Count < waitingRecipesMax) {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                waitingRecipeSOList.Add(waitingRecipeSO);

                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject) {
        foreach (RecipeSO waitingRecipeSO in waitingRecipeSOList) {
            // For each RecipeSO that is awaiting delivery

            if (waitingRecipeSO.kitchenObjectSOList.Count != plateKitchenObject.GetKitchenObjectSOList().Count) {
                // The current RecipeSO and plateKitchenObject.kitchenObjectSOList do not have the same number of items
                continue;
            }

            bool plateContentsMatchesRecipe = true;
            foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList) {
                // For each KitchenObjectSO in the current RecipeSO

                bool ingredientFound = false;
                foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList()) {
                    // For each KitchenObjectSO on the PlateKitchenObject

                    if (recipeKitchenObjectSO == plateKitchenObjectSO) {
                        ingredientFound = true;
                        break;
                    }
                }
                if (!ingredientFound) {
                    plateContentsMatchesRecipe = false;
                    break;
                }
            }
            if (plateContentsMatchesRecipe) {
                waitingRecipeSOList.Remove(waitingRecipeSO);
                OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                OnRecipeSucceeded?.Invoke(this, EventArgs.Empty);
                successfulRecipesCount++;
                return;
            }
        }

        // No matches found; Player did not deliver a correct recipe
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
    }

    public List<RecipeSO> GetWaitingRecipeSOList() {
        return waitingRecipeSOList;
    }

    public int GetSuccessfulRecipesCount() {
        return successfulRecipesCount;
    }

}
