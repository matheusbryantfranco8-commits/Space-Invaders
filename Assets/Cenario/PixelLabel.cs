using UnityEngine;
using UnityEngine.UI;

// Fonte de cinco colunas. Cada coluna guarda sete pixels, do topo à base.
public sealed class PixelLabel : MaskableGraphic
{
    const string Keys = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789:-.!/+";
    static readonly byte[,] Glyph = {
        {126,9,9,9,126},{127,73,73,73,54},{62,65,65,65,34},{127,65,65,34,28},
        {127,73,73,73,65},{127,9,9,9,1},{62,65,73,73,122},{127,8,8,8,127},
        {65,65,127,65,65},{32,64,65,63,1},{127,8,20,34,65},{127,64,64,64,64},
        {127,2,12,2,127},{127,4,8,16,127},{62,65,65,65,62},{127,9,9,9,6},
        {62,65,81,33,94},{127,9,25,41,70},{38,73,73,73,50},{1,1,127,1,1},
        {63,64,64,64,63},{31,32,64,32,31},{127,32,24,32,127},{99,20,8,20,99},
        {3,4,120,4,3},{97,81,73,69,67},
        {62,81,73,69,62},{0,66,127,64,0},{98,81,73,73,70},{34,65,73,73,54},
        {24,20,18,127,16},{39,69,69,69,57},{62,73,73,73,50},{1,113,9,5,3},
        {54,73,73,73,54},{38,73,73,73,62},{0,0,36,0,0},{8,8,8,8,8},
        {0,96,96,0,0},{0,0,95,0,0},{32,16,8,4,2},{8,8,62,8,8}
    };
    string value = "";
    public void Set(string text)
    {
        if (text == value) return;
        value = text;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var r = rectTransform.rect;
        float advance = Mathf.Max(1, value.Length * 6 - 1);
        float size = Mathf.Min(r.width / advance, r.height / 7);
        for (int layer=0; layer<2; layer++)
        {
            Color32 tint = layer==0 ? new Color32(48,24,36,230) : (Color32)color;
            float offset = layer==0 ? .55f : 0;
            for (int i=0; i<value.Length; i++)
            {
                char c = value[i];
                int g = Keys.IndexOf(c == 'Ó' ? 'O' : c == 'Í' ? 'I' : c == 'Ç' ? 'C' : c);
                if (g<0) continue;
                for (int col=0; col<5; col++)
                for (int row=-2; row<9; row++)
                {
                    if (row < 0) { if ((c != 'Í' && c != 'Ó') || col != 1-row) continue; }
                    else if (row >= 7) { if (c != 'Ç' || col != 9-row) continue; }
                    else if ((Glyph[g,col] & (1<<row))==0) continue;
                    float x = (6*i+col-advance/2+offset)*size;
                    float y = (2.5f-row-offset)*size;
                    float w = size*1.025f;
                    int v = mesh.currentVertCount;
                    mesh.AddVert(new Vector3(x,y),tint,Vector2.zero);
                    mesh.AddVert(new Vector3(x,y+w),tint,Vector2.zero);
                    mesh.AddVert(new Vector3(x+w,y+w),tint,Vector2.zero);
                    mesh.AddVert(new Vector3(x+w,y),tint,Vector2.zero);
                    mesh.AddTriangle(v,v+1,v+2);
                    mesh.AddTriangle(v,v+2,v+3);
                }
            }
        }
    }
}
