import os
import struct

def is_dotnet_assembly(path):
    """Return True if DLL contains a .NET/CLR metadata header."""
    try:
        with open(path, 'rb') as f:
            # --- PE header check ---
            if f.read(2) != b'MZ':  # DOS header
                return False
            f.seek(0x3C)
            pe_offset = struct.unpack('<I', f.read(4))[0]
            f.seek(pe_offset)
            if f.read(4) != b'PE\0\0':
                return False

            # Skip COFF header (20 bytes)
            f.seek(20, 1)
            # Read Optional Header magic
            magic = struct.unpack('<H', f.read(2))[0]

            # Skip to Data Directories
            if magic == 0x10b:     # PE32
                clr_header_offset = 208
            elif magic == 0x20b:   # PE32+
                clr_header_offset = 224
            else:
                return False

            f.seek(-2 + clr_header_offset, 1)
            data_dirs = f.read(128)  # 16 directories * 8 bytes
            # 15th data directory (index 14) = CLR Runtime Header
            clr_rva, clr_size = struct.unpack_from('<II', data_dirs, 14 * 8)
            return clr_rva != 0 and clr_size != 0
    except Exception:
        return False


def check_dependencies(folder="Dependencies"):
    if not os.path.isdir(folder):
        print(f"Folder not found: {folder}")
        return
    print(f"Checking DLL metadata in: {os.path.abspath(folder)}\n")
    for dll in os.listdir(folder):
        if dll.lower().endswith(".dll"):
            path = os.path.join(folder, dll)
            result = is_dotnet_assembly(path)
            print(f"[{'OK' if result else 'BAD'}] {dll}")


if __name__ == "__main__":
    check_dependencies("Dependencies")
