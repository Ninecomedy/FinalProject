using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cainos.LucidEditor;

namespace Cainos.PixelArtPlatformer_VillageProps
{
    public class Chest : MonoBehaviour
    {
        [FoldoutGroup("Reference")]
        public Animator animator;

        [FoldoutGroup("Settings")]
        public ShopManager shopManager;

        [FoldoutGroup("Runtime"), ShowInInspector, DisableInEditMode]
        public bool IsOpened
        {
            get { return isOpened; }
            private set
            {
                isOpened = value;
                if (animator != null)
                    animator.SetBool("IsOpened", isOpened);
            }
        }
        private bool isOpened;

        private bool playerInRange = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                Open();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                Close();

                if (shopManager != null)
                    shopManager.CloseShop();
            }
        }

        public void Open()
        {
            IsOpened = true;
        }

        public void Close()
        {
            IsOpened = false;
        }

        public void Interact()
        {
            Debug.Log("Interacted with chest!");

            if (IsOpened && playerInRange)
            {
                if (shopManager != null)
                    shopManager.ToggleShop();
                else
                    Debug.Log("shopManager is null");
            }
        }
    }
}