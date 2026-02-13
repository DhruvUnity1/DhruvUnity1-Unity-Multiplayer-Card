// using System.Collections.Generic;
// using UnityEngine;

// public class CardSelectionManager : MonoBehaviour
// {
//     public static CardSelectionManager Instance;

//     public List<int> selectedCards = new();

//     void Awake()
//     {
//         Instance = this;
//     }

//     public void SelectCard(int cardId)
//     {
//         if (!selectedCards.Contains(cardId))
//             selectedCards.Add(cardId);
//     }

//     public void UnselectCard(int cardId)
//     {
//         selectedCards.Remove(cardId);
//     }

//     public void EndTurn()
//     {
//         NetworkGameManager.Instance.end(
//             NetworkManager.Instance.LocalPlayerId,
//             selectedCards.ToArray()
//         );

//         selectedCards.Clear();
//     }
// }