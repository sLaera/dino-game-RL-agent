using System.Collections;
using System.Collections.Generic;
using Unity.Barracuda;
using Unity.MLAgents.Demonstrations;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.Serialization;

public class Config : MonoBehaviour
{
    public static Config Instance { get; private set; }

    [Header("Numero di env da 1 a 6")]
    public int NumberOfEnvs = 1;
    public int NumberOfLives = 1;
    public bool EnableRandom = true;
    public bool EnableCoin = true;
    public bool EnableSpeedIncrease = true;
    public bool RecordDemo = false;
    public string DemoName = "Dino1";
    public NNModel BrainModel = null;
    
    private void Awake() 
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
        //se si fa un record allora gli env sono settati a 1 automaticamente
        if (RecordDemo)
        {
            NumberOfEnvs = 1;
        }
        
        //se si inserisce un brain allora c'è un solo env con il brain sopra
        if (BrainModel != null)
        {
            NumberOfEnvs = 1;
            RecordDemo = false;
        }
        
        var envs = FindObjectsOfType<GameManager>();
        var i = 0;
        foreach (var env in envs)
        {
            if (i < NumberOfEnvs)
            {
                env.gameObject.SetActive(true);
            }
            else
            {
                env.gameObject.SetActive(false);
            }
            
            //disattiva tutti i brain e i record
            var demo = env.GetComponentInChildren<DemonstrationRecorder>();
            demo.Record = false;

            var agent = env.GetComponentInChildren<BehaviorParameters>();
            agent.Model = null;
            
            i++;
        }

        if (RecordDemo)
        {
            var demo = FindObjectOfType<DemonstrationRecorder>();
            demo.Record = RecordDemo;
            demo.DemonstrationName = DemoName;
        }

        if (BrainModel != null)
        {
            var player = FindObjectOfType<PlayerAgent>();
            player.GetComponent<BehaviorParameters>().Model = BrainModel;
        }
    }
}
