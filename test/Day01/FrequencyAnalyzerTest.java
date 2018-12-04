/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package Day01;

import Util.FileResource;
import java.io.IOException;
import java.util.stream.Stream;
import org.junit.Assert;
import org.junit.Test;
import org.junit.Rule;

/**
 *
 * @author Roberto
 */
public class FrequencyAnalyzerTest {
    
    @Rule
    public FileResource input = new FileResource("/Day01/input.txt");
    
    @Test
    public void testFirstExample() throws IOException {
        
        var solver = new Solver();
        var result = solver.Solve(new String[]{"+1", "-2", "+3", "+1"});
        
        Assert.assertEquals(3, result);
    }
    
    @Test
    public void testFirstExample2() throws IOException {
        
        var solver = new Solver();
        var result = solver.Solve(new String[]{"+1", "+1", "-2"});
        
        Assert.assertEquals(0, result);
    }  
    
    @Test
    public void testFirstExample3() throws IOException {
        
        var solver = new Solver();
        var result = solver.Solve(new String[]{"+1", "+1", "+1"});
        
        Assert.assertEquals(3, result);
    }    
    
    @Test
    public void testFirstExample4() throws IOException {
        
        var solver = new Solver();
        var result = solver.Solve(new String[]{"-1", "-2", "-3"});
        
        Assert.assertEquals(-6, result);
    }    
    
    @Test
    public void testFirstInput() throws IOException {
        
        var solver = new Solver();
        var result = solver.Solve(input.getContent());
        
        System.out.println(result);
        Assert.assertEquals(590, result);
    }  
}
