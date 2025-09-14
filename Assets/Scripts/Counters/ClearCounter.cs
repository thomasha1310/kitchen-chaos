using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter {

    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player) {
        if (!HasKitchenObject()) {
            // This ClearCounter does not have a KitchenObject

            if (player.HasKitchenObject()) {
                // Player has a Kitchen Object

                player.GetKitchenObject().SetKitchenObjectParent(this);
            } else {
                // Player does not have a KitchenObject

            }
        } else {
            // This ClearCounter has a KitchenObject

            if (player.HasKitchenObject()) {
                // Player has a KitchenObject

                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject)) {
                    // Player is holding a Plate

                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO())) {
                        // This ClearCounter has a KitchenObject that can be added to Plate

                        GetKitchenObject().DestroySelf();
                    }
                } else {
                    // Player is not holding a Plate

                    if (GetKitchenObject().TryGetPlate(out plateKitchenObject)) {
                        // This ClearCounter has a Plate

                        if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO())) {
                            // Player has a KitchenObject that can be added to Plate

                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                }
            } else {
                // Player does not have a KitchenObject

                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }

}
