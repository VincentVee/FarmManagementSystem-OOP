using FarmManagementSystem.Actions;
using System.ComponentModel.DataAnnotations;

namespace FarmManagementSystem.Models;

public abstract class FarmEntity
{

    private int _id;
    private static int _idCounter = 0;

    [Required]
    private  string _name;

    protected List<ActionRecord> _history = new List<ActionRecord>();

    public string Name { 
        get => _name; 
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name cannot be empty");
            _name = value;
        }
    }

    public int Id { 
        get => _id; 
        private set
        {
            if (value <= 0) throw new ArgumentException("Id must be positive");
            _id = value;
        }
    }

    protected FarmEntity(string name)
    {
       Name = name;
        _idCounter++;
       Id = _idCounter;
    }

    
    public abstract string Produce();
    protected void AddAction(string actionType, int quantity)
    {
        _history.Add(new ActionRecord(actionType,quantity));
    }
    public List<ActionRecord> GetHistory =>  _history;


}
