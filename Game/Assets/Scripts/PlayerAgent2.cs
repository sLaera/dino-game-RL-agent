using System;
using TMPro;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SocialPlatforms.Impl;

[RequireComponent(typeof(CharacterController))]
public class PlayerAgent : Agent
{
    private float _coin;
    private Vector3 _direction;
    private CharacterController _character;
    private GameManager _gameManager;
    [FormerlySerializedAs("jump Force")]
    public float JumpForce = 8f;

    [FormerlySerializedAs("gravity")]
    public float Gravity = 9.81f * 2f;
    public int Lives { get; private set; }

    public void Start()
    {
        _character = GetComponent<CharacterController>();
        _gameManager = GetComponentInParent<GameManager>();
        Lives = Config.Instance.NumberOfLives;
    }

    public override void OnEpisodeBegin()
    {
        _direction = Vector3.zero;
        SetReward(0);
        _gameManager.NewGame();
        Lives = Config.Instance.NumberOfLives;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        //1 obs - posizione del player lungo y
        sensor.AddObservation(transform.position.y);
        // 1 obs velocità
        sensor.AddObservation(_gameManager.GameSpeed);
        //1 obs n coin
        //sensor.AddObservation(_coin);

        //Obstacle nearestCoin = _gameManager.GetNearestObstacleFromPlayer(true);
        // 3 obs - posizione dell'ostacolo più vicino
        //sensor.AddObservation(nearestCoin == null ? new Vector3(100, 0, 0) : nearestCoin.transform.position);

        //Obstacle nearestEnemy = _gameManager.GetNearestObstacleFromPlayer(false);
        // 3 obs
        //sensor.AddObservation(nearestEnemy == null ? new Vector3(100, 0, 0) : nearestEnemy.transform.position);

        //removed perchè forse non va bene
        //1 obs - '1' ostacolo = coin; '0' ostacolo = cactus: 2= nulla
        //sensor.AddObservation(nearest == null ? 2 : nearest.name == "Coin(Clone)" ? 1 : 0);
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        var actions = actionBuffers.DiscreteActions[0];
        //0 non fa nulla
        if(actions == 0)
            AddReward(0.001f);//dare un comportamento di pigrizia
        //1 salta
        if (actions == 1)
            Jump();
        
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = 0;
        if (Input.GetButton("Jump"))
        {
            discreteActions[0] = 1;
        }
        // else if(Input.GetButton("Down"))
        // {
        //     discreteActions[0] = 2;
        // }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            AddReward(1f);
            plus_coin();
            var position = other.transform.position;
            Vector3 nuovaPosizione = new Vector3(position.x, position.y, position.z - 10);
            position = nuovaPosizione;
            other.transform.position = position;
            Destroy(other);
        }

        if (other.CompareTag("Obstacle"))
        {
            AddReward(-1f);
            Lives--;
            if (Lives <= 0)
            {
                _gameManager.GameOver();
                EndEpisode();
            }
        }
    }

    private void Update()
    {
        // if (_gameManager.Score % 100 == 0)
        // {
        //     AddReward(1);
        // }
        
        AddReward((float)(0.1 * Time.deltaTime));
        _direction += Gravity * Time.deltaTime * Vector3.down;
        _character.Move(_direction * Time.deltaTime);
    }

    private void Jump()
    {
        var position = transform.position;
        if (_character.isGrounded)
        {
            transform.position = position;
            _direction = Vector3.up * JumpForce;
        }
    }

    public float get_coin()
    {
        return _coin;
    }

    public void reset_coin()
    {
        _coin = 0;
    }

    public void plus_coin()
    {
        _coin += 1f;
    }

}
