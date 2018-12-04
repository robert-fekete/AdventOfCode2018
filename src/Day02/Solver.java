package Day02;

/**
 *
 * @author Roberto
 */
public class Solver {

    public int First(String[] input){
        
        var calculator = new ChecksumCalculator();
        
        for(var item: input){
            
            calculator.AddToChecksum(item);
        }
        
        return calculator.GetChecksum();
    }
    
    public String Second(String[] input){
        
        var selector = new BoxSelector();
        
        for(var item: input){
            selector.AddId(item);
        }
        
        return selector.GetCommonLetters();
    }
}
