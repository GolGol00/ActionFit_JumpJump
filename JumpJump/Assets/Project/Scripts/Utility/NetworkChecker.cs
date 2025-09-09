using NetworkConnector;

using UnityEngine;

    public class NetworkChecker : MonoBehaviour
    {
        [SerializeField] private GameObject networkPanel;

        private void Start()
        {
            NConnector.StartTracking();
            NConnector.SubscribeStatusChanged(ChangeState);
            ChangeState(true);
        }

        private void ChangeState(bool connected)
        {
            networkPanel.transform.SetAsLastSibling();
            networkPanel.SetActive(!connected);
        }

        private void OnDestroy()
        {
            NConnector.StopTracking();
            NConnector.UnsubscribeStatusChanged(ChangeState);
        }
    }
