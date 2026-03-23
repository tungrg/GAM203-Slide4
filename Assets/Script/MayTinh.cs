using Microsoft.VisualBasic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MayTinh
{
    public int Cong(int a, int b)
    {
        return a + b;
    }
    public int Tru(int a, int b)
    {
        return a - b;
    }
    public int Nhan(int a, int b)
    {
        
        return a * b;
    }
    public int Chia(int a, int b)
    {
        if (b == 0)
        {
            Debug.LogError("Cannot divide by zero");
            return 0; // Return a default value or handle as needed
        }
        return a / b;
        
    }
    
}
