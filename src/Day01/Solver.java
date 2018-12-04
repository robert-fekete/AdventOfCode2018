package Day01;

import Day01.FrequencyAnalyzer;
import java.util.HashSet;
import java.util.Set;

/**
 *
 * @author Roberto
 */
public class Solver {
    
    public int First(String[] input){
        
        var analyzer = new FrequencyAnalyzer();
        
        for(var line: input){
            
            var diff = Integer.parseInt(line);
            analyzer.AddDiff(diff);
        }
        
        return analyzer.GetCurrent();
    }
    
    public int Second(String[] input){
        
        var analyzer = new FrequencyAnalyzer();
        
        var history = new HashSet<Integer>();
        history.add(0);
        
        while(true){
            for(var line: input){

                var diff = Integer.parseInt(line);
                analyzer.AddDiff(diff);
                var current = analyzer.GetCurrent();
                
                if (history.contains(current)){
                    return analyzer.GetCurrent();
                }
                history.add(current);
            }
        }
    }
}
