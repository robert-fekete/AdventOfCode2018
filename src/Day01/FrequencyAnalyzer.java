/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package Day01;

/**
 *
 * @author Roberto
 */
public class FrequencyAnalyzer {
    
    private int currentFrequency = 0;
    
    public void AddDiff(int diff){
        
        currentFrequency += diff;
    }
    
    public int GetCurrent(){
        
        return currentFrequency;
    }
}
