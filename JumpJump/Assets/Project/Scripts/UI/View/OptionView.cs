using ProjectCore.Preference;
using UnityEngine;

public class OptionView : UI<OptionViewModel>
{
        
    protected override void BindViewModel()
    {
    }

    public void Toggle(int optionNumber)
    {
        ViewModel.Toggle(optionNumber);
        
        Prefs.SaveAll(); 
    }

    public void Restart()
    {
        ViewModel.Restart();
    }

}
