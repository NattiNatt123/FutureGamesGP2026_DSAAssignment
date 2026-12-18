using UnityEngine;
using static Computer;

[System.Serializable]

public class Computer : MonoBehaviour, IInteractable {

    [SerializeField] private TextAsset jsonFile;

    public class EmployeeArray {

    public Employee[] employees;

    }
public class Employee {
    public string name;
    public int employeeId;
    public bool hasEngineRoomClearance;
    public string lastEntranceInEngineRoom;
    public string lastExitFromEngineRoom;
    }

    public void OnInteract() {

        if(jsonFile == null) {
            Debug.LogWarning("JSON file is not assigned.");
            return;
        }

        EmployeeArray employeeArray = JsonUtility.FromJson<EmployeeArray>(jsonFile.text);

        if(employeeArray == null || employeeArray.employees == null || employeeArray.employees.Length == 0) {
            Debug.LogWarning("No employees found in the JSON file.");
            return;
        }
        foreach(Employee employee in employeeArray.employees) {
            Debug.Log("Name: " + employee.name);
            Debug.Log("Employee ID: " + employee.employeeId);
            Debug.Log("Has Engine Room Clearance: " + employee.hasEngineRoomClearance);
            Debug.Log("Last Entered: " + employee.lastEntranceInEngineRoom);
            Debug.Log("Last Exit: " + employee.lastExitFromEngineRoom);

    //        for (int i = 0; i<Mathf.Min(10, employeeArray.employees.Length); i++) 
    //    { 
    //        Employee emp = employeeArray.employees[i];
    //Debug.Log($"[{emp.employeeId}] {emp.name} | Clearance: {emp.hasEngineRoomClearance} | In: {emp.lastEntranceInEngineRoom}");
    //    } 
        }

    }
      
}
