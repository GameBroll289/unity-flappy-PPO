using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class BirdAgent : Unity.MLAgents.Agent
{
    private const int PipeSlots = 3;
    private const float ActivePipeMinX = -0.6f;
    private const float DefaultPipeX = 12f;
    private const float DefaultPipeTopY = 1.5f;
    private const float DefaultPipeBottomY = -1.5f;

    [SerializeField] private Player player;

    public override void Initialize()
    {
        if (player == null) {
            player = GetComponent<Player>();
        }
    }

    public override void OnEpisodeBegin()
    {
        if (GameManager.Instance != null && GameManager.Instance.trainingMode) {
            GameManager.Instance.Play();
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Bird state (2 inputs): vertical position and vertical velocity
        sensor.AddObservation(player.transform.position.y / 5f);
        sensor.AddObservation(player.VerticalVelocity / 10f);

        // Next 3 pipes (9 inputs): x, topY, bottomY for each slot
        Pipes[] allPipes = FindObjectsByType<Pipes>(FindObjectsSortMode.None);
        List<Pipes> activePipes = new List<Pipes>(allPipes.Length);

        for (int i = 0; i < allPipes.Length; i++) {
            if (allPipes[i].transform.position.x > ActivePipeMinX) {
                activePipes.Add(allPipes[i]);
            }
        }

        activePipes.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

        for (int i = 0; i < PipeSlots; i++) {
            float x = DefaultPipeX;
            float topY = DefaultPipeTopY;
            float bottomY = DefaultPipeBottomY;

            if (i < activePipes.Count) {
                Pipes pipe = activePipes[i];
                x = pipe.transform.position.x;
                topY = pipe.transform.position.y + pipe.gap * 0.5f;
                bottomY = pipe.transform.position.y - pipe.gap * 0.5f;
            }

            sensor.AddObservation(x / 12f);
            sensor.AddObservation(topY / 5f);
            sensor.AddObservation(bottomY / 5f);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (actions.DiscreteActions[0] == 1) {
            player.TriggerJump();
            AddReward(-0.01f);
        }

        AddReward(0.01f);

        if (player.transform.position.y > 5f) {
            AddReward(-1f);
            if (GameManager.Instance != null && GameManager.Instance.trainingMode) {
                EndEpisode();
            } else if (GameManager.Instance != null) {
                GameManager.Instance.GameOver();
            }
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<int> discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) ? 1 : 0;
    }
}
