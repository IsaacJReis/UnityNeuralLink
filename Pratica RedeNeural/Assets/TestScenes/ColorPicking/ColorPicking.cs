using UnityEngine;
using System.Collections;
using NeuralNetwork;
using UnityEngine.UI;
using System.Collections.Generic;

public class ColorPicking : MonoBehaviour
{
    private const double MinimumError = 0.01;
    private static NeuralNet net;
    private static List<DataSet> dataSets;


    public Text I1; 
    public Text I2;
    public GameObject pointer1;
    public GameObject pointer2;

    bool trained;
    int i = 0;

    private float nota1;
    private float nota2;

    void Start()
    {
        if (I1 == null || I2 == null)
        {
            Debug.LogError("Os campos I1 e I2 precisam ser preenchidos com componentes Text!");
        }

        net = new NeuralNet(2, 4, 1);
        dataSets = new List<DataSet>();

        if (pointer1 != null) pointer1.SetActive(false);
        if (pointer2 != null) pointer2.SetActive(false);

        Next();
    }

    void Next()
    {
        nota1 = Random.Range(0f, 10f);
        nota2 = Random.Range(0f, 10f);
        
        if (I1 != null) I1.text = "Nota 1: " + nota1.ToString("F1");
        if (I2 != null) I2.text = "Nota 2: " + nota2.ToString("F1");

        double[] C = { (double)(nota1 / 10f), (double)(nota2 / 10f) };
        
        // Se a rede já foi treinada, ela faz a previsão automaticamente
        if (trained)
        {
            double d = tryValues(C);
            
            // Maior que 0.5 = Aprovado (Pointer 1)
            // Menor ou igual a 0.5 = Reprovado (Pointer 2)
            if (pointer1 != null) pointer1.SetActive(d > 0.5);
            if (pointer2 != null) pointer2.SetActive(d <= 0.5);
        }
        else
        {
            // Se não treinou, mantém os ponteiros apagados
            if (pointer1 != null) pointer1.SetActive(false);
            if (pointer2 != null) pointer2.SetActive(false);
        }
    }

   
    // val = 1 para Aprovado, val = 0 para Reprovado
    public void BotaoClicado(int val) 
    {
        // 1. Se a rede AINDA NÃO foi treinada, ensina ela
        if (!trained)
        {
            double[] C = { (double)(nota1 / 10f), (double)(nota2 / 10f) };
            double[] v = { (double)val }; 

            dataSets.Add(new DataSet(C, v));
            i++;
            
            Debug.Log($"Exemplo {i} ensinado. Resposta: {(val == 1 ? "Aprovado" : "Reprovado")}");

            // Após 10 cliques, treina a rede
            if (i >= 10)
            {
                Debug.Log("Iniciando treinamento da rede...");
                net.Train(dataSets, MinimumError);
                trained = true;
                Debug.Log("Treinamento concluído! A rede agora fará previsões.");
            }
        }
        
        // 2. Gera uma nova rodada e mostra a previsão (ou mantém esperando o treino)
        Next();
    }

    double tryValues(double[] vals)
    {
        return net.Compute(vals)[0];
    }
}