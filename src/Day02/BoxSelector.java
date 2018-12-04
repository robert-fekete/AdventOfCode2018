package Day02;

import java.util.LinkedList;
import java.util.List;

/**
 *
 * @author Roberto
 */
public class BoxSelector {
    
    private final List<String> ids = new LinkedList<>();
    private String commonLetters = null;
    
    public void AddId(String id){
        
        if (commonLetters != null){
            return;
        }
        
        var match = GetSimilarId(id);
        if (match != null){
            SaveCommonLetters(id, match);
        }
        else{
            ids.add(id);
        }
    }
    
    public String GetCommonLetters(){
        
        return commonLetters;
    }
    
    private void SaveCommonLetters(String a, String b){
        
        var builder = new StringBuilder();
        for(int i = 0; i < a.length(); i++){
            
            if (a.charAt(i) == b.charAt(i)){
                builder.append(a.charAt(i));
            }
        }
        
        commonLetters = builder.toString();
    }
    
    private String GetSimilarId(String newId){
        
        for(var id: ids){
            
            int diff = 0;
            for(int i = 0; i < id.length(); i++){
                if(newId.charAt(i) != id.charAt(i)){
                    diff++;
                }
                if (diff > 1){
                    break;
                }
            }
            if (diff == 1){
                return id;
            }
        }
        
        return null;
    }
}
