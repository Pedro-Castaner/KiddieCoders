using UnityEngine;
using UnityEngine.UI;

public class InstructionsAutoClose : MonoBehaviour
{
    [Header("Instrucciones")]
    public Button[] _instructions;
    private int instructionIndex;

    void Start()
    {
        if (_instructions == null || _instructions.Length == 0)
        {
            Debug.LogWarning("InstructionsAutoClose: no hay instrucciones asignadas.");
            return;
        }

        // Desactiva todas las instrucciones excepto la primera
        for (int i = 0; i < _instructions.Length; i++)
        {
            _instructions[i].gameObject.SetActive(i == 0);
        }

        instructionIndex = 0;
    }

    public void CloseInstruction()
    {
        if (_instructions == null || _instructions.Length == 0) return;

        // Desactiva la instrucción actual
        _instructions[instructionIndex].gameObject.SetActive(false);
        instructionIndex++;

        // Activa la siguiente si existe
        if (instructionIndex < _instructions.Length)
        {
            _instructions[instructionIndex].gameObject.SetActive(true);
        }
        else
        {
            // No hay más instrucciones
            Debug.Log("InstructionsAutoClose: todas las instrucciones completadas.");
        }
    }
}