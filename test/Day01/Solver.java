package Day01;

import java.util.stream.Stream;

/**
 *
 * @author Roberto
 */
public class Solver {

    
    public int Solve(String[] input){
        
        var analyzer = new FrequencyAnalyzer();
        
        for(var line: input){
            
            var diff = Integer.parseInt(line);
            analyzer.AddDiff(diff);
        }
        
        return analyzer.GetCurrent();
    }
}
