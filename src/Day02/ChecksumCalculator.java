package Day02;

import java.util.HashMap;
import java.util.Map;

/**
 *
 * @author Roberto
 */
public class ChecksumCalculator {

    private int twos = 0;
    private int threes = 0;
    
    public void AddToChecksum(String value){
        
        var grouping = GroupCharacters(value);
        if (grouping.containsValue(2)){
            twos++;
        }
        if(grouping.containsValue(3)){
            threes++;
        }
    }
    
    public int GetChecksum(){
        
        return twos * threes;
    }
    
    private Map<Character, Integer> GroupCharacters(String value){
        
        var grouping = new HashMap<Character, Integer>();
        for(var c: value.toCharArray()){
            
            if (!grouping.containsKey(c)){
                grouping.put(c, 1);
            }
            else{
                grouping.put(c, grouping.get(c) + 1);
            }
        }
        
        return grouping;
    }
}
