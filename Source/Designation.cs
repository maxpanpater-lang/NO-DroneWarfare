using System;
namespace DroneWarfare {
 public static class Designation {
    public static int Kind(string id){
        if(string.IsNullOrEmpty(id))return -1;
        string[] labels={"DW_FPV","DW_Chaklun","DW_LongRange"};
        for(int i=0;i<labels.Length;i++)
            if(id.Equals(labels[i],StringComparison.OrdinalIgnoreCase)||id.StartsWith(labels[i]+"_",StringComparison.OrdinalIgnoreCase))return i;
        return -1;
    }
 }
}
